(() => {
    document.addEventListener('DOMContentLoaded', (event) => {
        const openerWindow = window.opener as Window;
        const h = new URLSearchParams(window.location.search)?.get('h');
        let constructObj = h && openerWindow?.constructObjs && openerWindow.constructObjs[h] as EditDocumentConstructObj;

        // handle page refresh
        if (constructObj) {
            // show error toasts, if any
            if (Array.isArray(constructObj.errors)) {
                for (let errorMessage of constructObj.errors) {
                    ej.notifications.ToastUtility.show({
                        content: errorMessage,
                        target: document.body,
                        position: { X: 'Center', Y: 'Top' },
                        cssClass: 'e-toast-danger',
                        icon: 'e-toast-error-icon',
                        timeOut: 0,
                        showCloseButton: true,
                        width: '46%',
                    });
                }
                delete constructObj.errors;
            }
            sessionStorage.setItem('de-constructObj', JSON.stringify(constructObj));
            delete openerWindow.constructObjs[h];
        } else {
            const json = sessionStorage.getItem('de-constructObj');
            if (json) {
                constructObj = JSON.parse(json);
            } else if (openerWindow) {
                // no data: exiting...
                window.close();
                return;
            }
        }

        const documentName = constructObj?.documentName;
        const loginId = constructObj?.loginId || 'Guest user';
        const isReadOnly = !!constructObj?.isReadOnly;
        const mergeFields = Array.isArray(constructObj?.mergeFields) && !!constructObj?.mergeFields.length
            ? Array.from(constructObj?.mergeFields) : null;

        const toolbarItems/*: CustomToolbarItemModel*/ = [
            {
                prefixIcon: 'e-de-ctnr-upload',
                tooltipText: 'Save the document and return to the main window (Ctrl+S)',
                text: 'Save & Close',
                id: 'SaveAndClose',
                disabled: true,
                visible: !!openerWindow,
            }, {
                prefixIcon: 'e-de-ctnr-download',
                tooltipText: 'Download the document',
                text: 'Download',
                id: 'Download',
                disabled: false,
            }, {
                prefixIcon: 'e-de-ctnr-print',
                tooltipText: 'Print the document (Ctrl+P)',
                text: 'Print',
                id: 'Print',
                disabled: false,
            },
            'Open',
            'Separator',
            'Undo',
            'Redo',
            'Separator',
            {
                prefixIcon: 'e-rename-3',
                tooltipText: 'Insert Merge Field (Ctrl+F9)',
                text: 'Merge Field',
                id: 'InsertEditField',
                disabled: isReadOnly,
                visible: !!mergeFields,
                width: 78,
            },
            {
                prefixIcon: 'e-conditional-formatting',
                tooltipText: 'Edit Field (Ctrl+F9)',
                text: 'Edit Field',
                id: 'InsertEditField',
                disabled: isReadOnly,
                visible: false,
                width: 78,
            },
            'Image',
            'Table',
            'Hyperlink',
            'Bookmark',
            'TableOfContents',
            'Separator',
            'Header',
            'Footer',
            'PageSetup',
            'PageNumber',
            'Break',
            'InsertFootnote',
            'InsertEndnote',
            'Separator',
            'Find',
            'Separator',
            'LocalClipboard',
        ];

        // Disable the animation for all components, regardless of the individual component's animation settings.
        ej.base.setGlobalAnimation(ej.base.GlobalAnimationMode.Disable);

        // Initialize Document Editor component.
        // https://ej2.syncfusion.com/documentation/api/document-editor-container/
        const container/*: DocumentEditorContainer*/ = new ej.documenteditor.DocumentEditorContainer({
            enableCsp: true, // Enables the rendering with strict Content Security policy. (but does not resolve all CSP issues...)
            enableToolbar: true,
            enableComment: true,
            restrictEditing: isReadOnly,
            serviceUrl: '/em/api/documenteditor/',
            headers: constructObj?.headers,
            documentEditorSettings: { showRuler: true },
            toolbarItems: toolbarItems,
        });

        container.toolbarClick = (args/*: ClickEventArgs*/): void => {
            switch (args.item.id) {
                case 'SaveAndClose':
                    save();
                    break;
                case 'Print':
                    print();
                    break;
                case 'Download':
                    download();
                    break;
                case 'InsertEditField':
                    openMergeFieldDialog();
                    break;
            }
        };

        // https://ej2.syncfusion.com/documentation/api/document-editor
        let editor/*: DocumentEditor*/;
        let fieldEditToast;

        container.created = () => {
            autoResize();

            // DocumentEditor instance: 
            editor = container.documentEditor;
            editor.currentUser = loginId;

            if (documentName) {
                editor.documentName = documentName;
                window.document.title = documentName;
            }

            // open sfdt document
            if (constructObj?.data) {
                editor.open(constructObj.data);
            }

            editor.selectionChange = (args) => {
                // fix cursor blinking while moving
                const caretElement = args.source.selection.caret as HTMLElement;
                if (caretElement) {
                    caretElement.style.animation = 'none';
                    caretElement.offsetHeight; /* trigger reflow */
                    caretElement.style.animation = null;
                }

                if (!!mergeFields) {
                    setTimeout(() => {
                        const isInField = args.source.selection.isInField;
                        container.toolbar.toolbar.hideItem(8, isInField); // Insert Merge Field button
                        container.toolbar.toolbar.hideItem(9, !isInField); // Edit Merge Field button
                    });
                }
            };

            if (!isReadOnly) {
                container.contentChange = (args) => {
                    window.addEventListener('beforeunload', beforeUnloadHandler);
                    args.source.toolbar.enableItems(0, true);

                    const fieldInfo = args.source.documentEditor.selection.getFieldInfo();
                    if (fieldInfo) {
                        const fieldName = getFieldName(fieldInfo.code);
                        if (fieldName && getFieldResult(fieldName) !== fieldInfo.result) {
                            if (!fieldEditToast || fieldEditToast.isDestroyed) {
                                fieldEditToast = ej.notifications.ToastUtility.show({
                                    title: 'Caution!',
                                    content: "You're modifying a placeholder text for a Merge Field. To edit the merge field, right click on the field and select 'Edit Field&hellip;'",
                                    target: document.body,
                                    position: { X: 'Center', Y: 'Top' },
                                    cssClass: 'e-toast-warning',
                                    icon: 'e-toast-warning-icon',
                                    timeOut: 0,
                                    showCloseButton: true,
                                    width: '46%',
                                    close: (args) => {
                                        args.toastObj.destroy();
                                    },
                                });
                            }
                        } else if (fieldEditToast) {
                            fieldEditToast.hide();
                        }
                    }
                };

                editor.beforeFileOpen = (args) => {
                    window.addEventListener('beforeunload', beforeUnloadHandler);
                    container.toolbar.enableItems(0, true);
                };

                // Add custom right-click menu options.
                if (!!mergeFields) {
                    const menuItems = [
                        {
                            text: 'Insert Field&hellip;',
                            id: '_insert_tag',
                            iconCss: 'e-icons e-rename-3',
                        }, {
                            text: 'Edit Field&hellip;',
                            id: '_edit_tag',
                            iconCss: 'e-icons e-conditional-formatting',
                        },
                        {
                            separator: true,
                            id: '_separator_1',
                        }
                    ];

                    editor.contextMenu.addCustomMenu(menuItems, false);

                    editor.customContextMenuSelect = (args) => {
                        switch (args.id) {
                            case editor.element.id + '_insert_tag':
                            case editor.element.id + '_edit_tag':
                                openMergeFieldDialog();
                                break;
                        }
                    };

                    editor.customContextMenuBeforeOpen = (args) => {
                        const insertTag = document.getElementById(editor.element.id + '_insert_tag');
                        const editTag = document.getElementById(editor.element.id + '_edit_tag');

                        if (editor.selection.isInField) {
                            insertTag.style.display = 'none';
                            editTag.style.display = 'block';
                        } else {
                            insertTag.style.display = 'block';
                            editTag.style.display = 'none';
                        }
                    };
                }

                // Add keyboard shortcut.
                editor.keyDown = (args/*: DocumentEditorKeyDownEventArgs*/) => {
                    const event = args.event as KeyboardEvent;
                    const keyCode: number = event.which || event.keyCode;
                    const isCtrlKey: boolean = event.ctrlKey || event.metaKey || keyCode === 17;
                    const isAltKey: boolean = event.altKey || keyCode === 18;
                    const isShiftKey: boolean = event.shiftKey || keyCode === 16;

                    // Ctrl + S: Save
                    if (isCtrlKey && !isAltKey && !isShiftKey && keyCode === 83 /* S */) {
                        args.isHandled = true;
                        if (openerWindow) save(); else download();
                        event.preventDefault();
                    }

                    // Ctrl + F9: open Insert Merge Field dialog (same as in winword)
                    if (!!mergeFields && isCtrlKey && !isAltKey && !isShiftKey && keyCode === 120 /* F9 */) {
                        args.isHandled = true;
                        openMergeFieldDialog();
                        event.preventDefault();
                    }

                    // Alt + Shift + D: Insert current date field (same as in winword)
                    if (!isCtrlKey && isAltKey && isShiftKey && keyCode === 68 /* D */) {
                        args.isHandled = true;
                        editor.editor.insertField('DATE \\@ "dd/MM/yyyy"', new Date().toLocaleDateString());
                        event.preventDefault();
                    }

                    // Alt + Shift + T: Insert current time field (same as in winword)
                    if (!isCtrlKey && isAltKey && isShiftKey && keyCode === 84 /* T */) {
                        args.isHandled = true;
                        editor.editor.insertField('TIME \\@ "h:mm am/pm"', new Date().toLocaleTimeString());
                        event.preventDefault();
                    }
                };

                // Set spell check options.
                editor.enableSpellCheck = true;
                editor.spellChecker.languageID = 1033; // 1033 for English (United States)
                editor.spellChecker.removeUnderline = false;
                editor.spellChecker.allowSpellCheckAndSuggestion = true;
                editor.spellChecker.enableOptimizedSpellCheck = true;

                // Clean spellChecker's data when closing window
                window.addEventListener('beforeunload', _ => {
                    localStorage.removeItem(editor.spellChecker.uniqueKey);
                });
            }
        };

        // Render Document Editor component and remove loader.
        container.appendTo('#DocumentEditor');
        document.getElementById('loader').remove();

        // Init the 'Insert Merge Field' dialog.
        let comboBoxObj;
        let checkboxObj;
        const dialogObj/*: Dialog*/ = new ej.popups.Dialog({
            header: 'Insert Merge Field',
            content: document.getElementById('mergeTagDialogContent'),
            showCloseIcon: true,
            allowDragging: true,
            visible: false,
            isModal: true,
            buttons: [
                {
                    buttonModel: { isPrimary: true, content: 'Insert Field', disabled: true },
                    click: (e: PointerEvent) => {
                        const fieldName = comboBoxObj.value?.trim();
                        if (fieldName) {
                            editor.editorHistory.beginUndoAction();
                            if (checkboxObj.checked) insertMergeField(fieldName);
                            else insertMergeTag(fieldName);
                            editor.editorHistory.endUndoAction();
                        }
                        dialogObj.hide();
                        editor.focusIn();
                    }
                },
                {
                    buttonModel: { isPrimary: false, content: 'Cancel' },
                    click: (e: PointerEvent) => {
                        dialogObj.hide();
                        editor.focusIn();
                    },
                },
            ],
            target: document.querySelector('body'),
            width: '550px',
            beforeOpen: () => {
                checkboxObj = new ej.buttons.CheckBox({
                    label: 'Use advanced merge fields for custom formatting',
                    enablePersistence: true,
                    change: (args) => {
                        comboBoxObj.dataSource = getMergeFieldsComboBoxDataSource(args.checked);
                        comboBoxObj.dataBind();
                    },
                });
                checkboxObj.appendTo("#checkbox");

                // Init ComboBox with merge fields.
                comboBoxObj = new ej.dropdowns.ComboBox({
                    dataSource: getMergeFieldsComboBoxDataSource(checkboxObj.checked),
                    fields: { groupBy: 'category', text: 'text', value: 'field' },
                    allowFiltering: true,
                    filterType: 'Contains',
                    noRecordsTemplate: '',
                    placeholder: 'Type or select a merge field&hellip;',
                    change: (args) => {
                        const btn = dialogObj.getButtons(0);
                        const val = args.value;
                        if (btn) btn.disabled = !val || val.trim() === '' || /\s/g.test(val.trim());
                    },
                    filtering: e => {
                        const btn = dialogObj.getButtons(0);
                        const val = e.text;
                        if (btn) btn.disabled = !val || val.trim() === '' || /\s/g.test(val.trim());
                    },
                });
                comboBoxObj.appendTo('#list');
                document.getElementById('mergeTagDialogContent').classList.remove('invisible');
                const btn = dialogObj.getButtons(0);
                if (btn) btn.disabled = !comboBoxObj.value;
                setTimeout(() => comboBoxObj.focusIn());
            },
            beforeClose: () => {
                checkboxObj?.destroy();
                comboBoxObj?.destroy();
            },
            close: () => {
                setTimeout(() => editor.focusIn());
            }
        });
        dialogObj.appendTo('#mergeTagDialog');

        // Init the 'Edit Merge Field' dialog.
        let editFieldObj;
        const editFieldDialogObj/*: Dialog*/ = new ej.popups.Dialog({
            header: 'Edit Field',
            content: document.getElementById("editMergeFieldDialogContent"),
            showCloseIcon: true,
            allowDragging: true,
            visible: false,
            isModal: true,
            buttons: [
                {
                    buttonModel: { isPrimary: true, content: 'Change Field' },
                    click: (e: PointerEvent) => {
                        const fieldCode = editFieldObj.value;
                        const fieldName = getFieldName(fieldCode);
                        if (fieldName) {
                            editor.editor.setFieldInfo({ code: fieldCode, result: getFieldResult(fieldName) });
                            editFieldDialogObj.hide();
                        }
                    }
                },
                {
                    buttonModel: { isPrimary: false, content: 'Cancel' },
                    click: (e: PointerEvent) => {
                        editFieldDialogObj.hide();
                    },
                },
            ],
            target: document.querySelector('body'),
            width: '550px',
            beforeOpen: () => {
                const fieldInfo/*: FieldInfo*/ = editor.selection.getFieldInfo();
                editFieldObj = new ej.inputs.TextBox({
                    value: fieldInfo.code,
                    enablePersistence: false,
                    input: (args) => {
                        const btn = editFieldDialogObj.getButtons(0);
                        setTimeout(() => {
                            if (btn) btn.disabled = !getFieldName(args.value);
                        });
                    },
                });
                const btn = editFieldDialogObj.getButtons(0);
                if (btn) btn.disabled = !getFieldName(editFieldObj.value);
                editFieldObj.appendTo('#editField');
                setTimeout(() => editFieldObj.focusIn());
                document.getElementById('editMergeFieldDialogContent').classList.remove('invisible');
            },
            beforeClose: () => {
                editFieldObj?.destroy();

                const endOffset = editor.selection.endOffset;
                if (endOffset) editor.selection.select(endOffset, endOffset);
            },
            close: () => {
                setTimeout(() => editor.focusIn());
            }
        });
        editFieldDialogObj.appendTo('#editMergeFieldDialog');

        // Init the 'Save As' dialog.
        let textBoxObj;
        const saveAsdialogObj/*: Dialog*/ = new ej.popups.Dialog({
            header: 'Save As',
            content: document.getElementById('saveAsDialogContent'),
            showCloseIcon: true,
            allowDragging: true,
            visible: false,
            isModal: true,
            buttons: [
                {
                    buttonModel: { isPrimary: true, content: 'Save Document' },
                    click: (e: PointerEvent) => {
                        if (textBoxObj.value) {
                            editor.documentName = textBoxObj.value;
                            saveAsdialogObj.hide();
                            postDocumentToOpener();
                        } else {
                            textBoxObj.focusIn();
                        }
                    }
                },
                {
                    buttonModel: { isPrimary: false, content: 'Cancel' },
                    click: (e: PointerEvent) => {
                        saveAsdialogObj.hide();
                        editor.focusIn();
                    },
                },
            ],
            target: document.querySelector('body'),
            width: '550px',
            beforeOpen: () => {
                // Init TextBox for document name input field
                textBoxObj = new ej.inputs.TextBox({
                    placeholder: 'Type the document name&hellip; (required)',
                    input: e => {
                        const btn = saveAsdialogObj.getButtons(0);
                        if (btn) btn.disabled = !e.value || e.value.trim() === '';
                    },
                });
                textBoxObj.appendTo('#documentName');
                document.getElementById('saveAsDialogContent').classList.remove('invisible');
                const btn = saveAsdialogObj.getButtons(0);
                if (btn) btn.disabled = !textBoxObj.value;
                setTimeout(() => textBoxObj.focusIn());
            },
            beforeClose: () => {
                textBoxObj?.destroy();
            },
            close: () => {
                setTimeout(() => editor.focusIn());
            }
        });
        saveAsdialogObj.appendTo('#saveAsDialog');

        function save() {
            if (editor.documentName) {
                postDocumentToOpener();
            } else {
                saveAsdialogObj.show();
            }
        }

        /** Send the document to the opener. */
        function postDocumentToOpener() {
            const sfdt = editor.serialize();
            const promise = editor.saveAsBlob('Docx') as Promise<Blob>;
            promise.then(blob => {
                const message: EditDocumentMessage = {
                    sfdt: sfdt,
                    blob: blob,
                    contentType: 'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
                    documentId: constructObj?.documentId,
                    documentName: editor.documentName,
                };

                try {
                    openerWindow.postMessage(message);
                    window.removeEventListener('beforeunload', beforeUnloadHandler);
                    window.close();
                } catch {
                    ej.popups.DialogUtility.alert({
                        title: 'Whoops!',
                        content: "Looks like there was a glitch saving your document. Don't worry, your work is still safe. Try saving again in a moment, or if that doesn't work, our customer service team is happy to help!",
                        showCloseIcon: true,
                        closeOnEscape: true,
                        isDraggable: true,
                    });
                }
            });
        }

        /** Download current document as a .docx file. */
        function download() {
            const fileName = editor.documentName ?? 'Untitled';
            const format = 'Docx'; // FormatType: 'Docx', Html', 'Txt' 'Sfdt', 'Dotx', 'Rtf'
            editor.save(fileName, format);
        }

        function getMergeFieldsComboBoxDataSource(isAdvancedField: boolean) {
            return mergeFields.map(x => ({
                category: x.category,
                field: x.field,
                text: isAdvancedField ? x.field : '[[' + x.field + ']]',
            }));
        }

        function openMergeFieldDialog() {
            editor.focusIn();

            if (editor.selection.isInField) {
                editor.selection.selectField();
                editFieldDialogObj.show();
            } else {
                dialogObj.show();
            }
        }

        function insertMergeTag(fieldName: string) {
            let fieldCode = fieldName.replace(/[\r\n]+/g, '');
            editor.editor.insertText('[[' + fieldCode + ']] ');
        }

        function insertMergeField(fieldName: string) {
            let fieldCode = ' MERGEFIELD  ' + fieldName.replace(/[\r\n\s]+/g, '');

            // date and number format; user can change it in MS Word: open .docx file, press Alt+F9, edit merge fields
            if (fieldName.toUpperCase().indexOf('DATE') > -1) {
                fieldCode += ' \\@ MM/dd/yyyy'; // month and day with leading zeros: 01/31/2000
            } else if (fieldName.toUpperCase().indexOf('SHARES') > -1) {
                fieldCode += ' \\# #,0'; // whole number with comma thousand separator: 123456.78 -> 123,457
            }

            fieldCode += '  \\* MERGEFORMAT ';

            editor.editor.insertField(fieldCode, getFieldResult(fieldName));
            editor.editor.insertText(' ');
        }

        function getFieldResult(fieldName: string) {
            // Tip: '\u00AB' and '\u00BB' are Double Angle Quotation Marks, MS Word uses these symbols for merge fields
            // We've tried changing it to '[[' and ']]', but this caused formatting problems when merging the document.
            return fieldName ? '\u00AB' + fieldName + '\u00BB' : fieldName;
        }

        function getFieldName(fieldCode: string) {
            const a = /^\s*MERGEFIELD\s+([A-Za-z][A-Za-z0-9:]*)/.exec(fieldCode);
            return a && a[1];
        }

        function print() {
            editor.print();
        }

        /** Warns the user about unsaved changes. */
        function beforeUnloadHandler(event: BeforeUnloadEvent) {
            event.preventDefault();
            event.returnValue = true;
        }

        /** Update DocumentEditorContainer's dimensions based on the current browser window size. */
        function autoResize() {
            const resize = () => {
                const h = Math.max(document.documentElement.clientHeight || 0, window.innerHeight || 0);
                container.height = h;
                // see also container.resize(w, h);
            };
            let timeout: number;
            resize();
            window.addEventListener('resize', (event) => {
                window.clearTimeout(timeout);
                timeout = window.setTimeout(resize, 200);
            });
        }
    });
})();
