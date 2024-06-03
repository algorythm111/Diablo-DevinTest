(() => {
    document.addEventListener("DOMContentLoaded", (event) => {
        const targetWindow = window.opener as Window;
        let constructObj = window.constructObj as EditDocumentConstructObj;

        // handle page refresh
        if (constructObj) {
            sessionStorage.setItem("de-constructObj", JSON.stringify(constructObj));
        } else {
            const json = sessionStorage.getItem("de-constructObj");
            if (json) constructObj = JSON.parse(json);
        }

        const documentName = constructObj?.documentName;
        const loginId = constructObj?.loginId || 'Guest user';
        const mergeTags = Array.from((constructObj?.mergeTags || []));

        // https://ej2.syncfusion.com/documentation/api/document-editor
        let editor/*: DocumentEditor*/;

        const saveToolbarItem/*: CustomToolbarItemModel*/ = {
            prefixIcon: "e-de-ctnr-upload",
            tooltipText: "Save the document and return to the main window",
            text: "Save & Close",
            id: "SaveAndClose",
            disabled: true,
        };

        const downloadToolbarItem/*: CustomToolbarItemModel*/ = {
            prefixIcon: "e-de-ctnr-download",
            tooltipText: "Download the document",
            text: "Download",
            id: "Download",
        };

        const printToolbarItem/*: CustomToolbarItemModel*/ = {
            prefixIcon: "e-de-ctnr-print",
            tooltipText: "Print the document",
            text: "Print",
            id: "Print",
        };

        const insertTagToolbarItem/*: CustomToolbarItemModel*/ = {
            prefixIcon: "e-de-cnt-track",
            tooltipText: "Insert Merge Field (Ctrl+F9)",
            text: "Merge Field",
            id: "InsertTag",
        };

        // Initialize Document Editor component
        // https://ej2.syncfusion.com/documentation/api/document-editor-container/
        const container/*: DocumentEditorContainer*/ = new ej.documenteditor.DocumentEditorContainer({
            enableToolbar: true,
            enableComment: true,
            // restrictEditing: true,
            serviceUrl: '/em/api/documenteditor/',
            headers: constructObj?.headers,
            documentEditorSettings: { showRuler: true },
            toolbarItems: [saveToolbarItem, printToolbarItem, downloadToolbarItem, 'Open', 'Separator', 'Undo', 'Redo', 'Separator', insertTagToolbarItem, 'Image', 'Table', 'Hyperlink', 'Bookmark', 'TableOfContents', 'Separator', 'Header', 'Footer', 'PageSetup', 'PageNumber', 'Break', 'InsertFootnote', 'InsertEndnote', 'Separator', 'Find', 'Separator', 'LocalClipboard'],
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
                case 'InsertTag':
                    openMergeFieldDialog();
                    break;
            }
        };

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

            editor.contentChange = (args) => {
                window.addEventListener('beforeunload', beforeUnloadHandler);
                container.toolbar.enableItems(0, true);
            };

            editor.beforeFileOpen = (args) => {
                window.addEventListener('beforeunload', beforeUnloadHandler);
                container.toolbar.enableItems(0, true);
            }

            // Add custom right-click menu options.
            const menuItems = [
                {
                    text: 'Insert Field...',
                    id: 'insert_tag',
                    iconCss: 'e-icons e-de-cnt-track',
                },
                {
                    text: 'Insert All Fields...',
                    id: 'insert_all_tags',
                    iconCss: 'e-icons e-de-cnt-track',
                },
                { separator: true }
            ];

            editor.contextMenu.addCustomMenu(menuItems, false);

            editor.customContextMenuSelect = function (args) {
                switch (args.id) {
                    case editor.element.id + 'insert_tag':
                        openMergeFieldDialog();
                        break;
                    case editor.element.id + 'insert_all_tags':
                        insertAllTags();
                        break;
                }
            };

            // Add keyboard shortcut.
            editor.keyDown = function (args/*: DocumentEditorKeyDownEventArgs*/) {
                const event = args.event as KeyboardEvent;
                const keyCode: number = event.which || event.keyCode;
                const isCtrlKey: boolean = event.ctrlKey || event.metaKey || keyCode === 17;
                const isAltKey: boolean = event.altKey || keyCode === 18;
                const isShiftKey: boolean = event.shiftKey || keyCode === 16;

                // Ctrl + F9: open Insert Merge Field dialog (same as in winword)
                if (isCtrlKey && !isAltKey && !isShiftKey && keyCode === 120 /* F9 */) {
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
            }

            // Set spell check options.
            editor.enableSpellCheck = true;
            editor.spellChecker.languageID = 1033; // 1033 for English (United States)
            editor.spellChecker.removeUnderline = false;
            editor.spellChecker.allowSpellCheckAndSuggestion = true;
            editor.spellChecker.enableOptimizedSpellCheck = true;

            // Clean spellChecker's data when closing window
            window.addEventListener('beforeunload', e => {
                localStorage.removeItem(editor.spellChecker.uniqueKey);
            });
        };

        // Render Document Editor component and remove loader.
        container.appendTo('#DocumentEditor');
        document.getElementById('loader').remove();

        // Init the 'Insert Merge Field' dialog.
        let comboBoxObj;
        const dialogObj/*: Dialog*/ = new ej.popups.Dialog({
            header: 'Merge Field',
            content: document.getElementById("mergeTagDialogContent"),
            showCloseIcon: true,
            allowDragging: true,
            visible: false,
            buttons: [
                {
                    buttonModel: { isPrimary: true, content: 'Insert Field', disabled: true },
                    click: () => {
                        const fieldName = comboBoxObj.value;
                        if (fieldName) insertMergeField(fieldName);
                        dialogObj.hide();
                        editor.focusIn();
                    }
                },
                {
                    buttonModel: { isPrimary: false, content: 'Cancel' },
                    click: () => {
                        dialogObj.hide();
                        editor.focusIn();
                    },
                },
            ],
            target: document.querySelector('body'),
            width: '450px',
            animationSettings: { effect: 'None' },
            beforeOpen: () => {
                // Init ComboBox with merge fields.
                comboBoxObj = new ej.dropdowns.ComboBox({
                    dataSource: mergeTags,
                    allowFiltering: true,
                    filterType: 'Contains',
                    noRecordsTemplate: '',
                    //sortOrder: 'Ascending',
                    placeholder: 'Type or select a merge field...',
                    change: () => {
                        const btn = dialogObj.getButtons(0);
                        if (btn) btn.disabled = !comboBoxObj.value;
                    },
                });
                comboBoxObj.appendTo('#list');
                document.getElementById('mergeTagDialogContent').style.visibility = 'visible';
                setTimeout(() => comboBoxObj.focusIn());
            },
            beforeClose: () => {
                comboBoxObj?.destroy();
            },
            close: () => {
                setTimeout(() => editor.focusIn());
            }
        });
        dialogObj.appendTo('#mergeTagDialog');

        // Init the 'Save As' dialog.
        let textBoxObj;
        const saveAsdialogObj/*: Dialog*/ = new ej.popups.Dialog({
            header: 'Save As',
            content: document.getElementById("saveAsDialogContent"),
            showCloseIcon: true,
            allowDragging: true,
            visible: false,
            buttons: [
                {
                    buttonModel: { isPrimary: true, content: 'Save Document' },
                    click: () => {
                        if (textBoxObj.value) {
                            editor.documentName = textBoxObj.value;
                            saveAsdialogObj.hide();
                            postDocumentToOpener();
                        }
                    }
                },
                {
                    buttonModel: { isPrimary: false, content: 'Cancel' },
                    click: () => {
                        saveAsdialogObj.hide();
                        editor.focusIn();
                    },
                },
            ],
            target: document.querySelector('body'),
            width: '550px',
            animationSettings: { effect: 'None' },
            beforeOpen: () => {
                // Init TextBox for document name input field
                textBoxObj = new ej.inputs.TextBox();
                textBoxObj.appendTo('#documentName');
                document.getElementById('saveAsDialogContent').style.visibility = 'visible';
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
                    documentId: constructObj?.documentId,
                    documentName: editor.documentName,
                };

                try {
                    targetWindow.postMessage(message);
                    window.removeEventListener('beforeunload', beforeUnloadHandler);
                    window.close();
                } catch {
                    ej.popups.DialogUtility.alert({
                        title: 'Whoops!',
                        content: "Looks like there was a glitch saving your document. Don't worry, your work is still safe. Try saving again in a moment, or if that doesn't work, our customer service team is happy to help!",
                        showCloseIcon: true,
                        closeOnEscape: true,
                        isDraggable: true,
                        animationSettings: { effect: 'None' }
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

        /** Insert all known merge fields (except for Image, Table or Group) separated by new line 
         *  into current cursor position. */
        function insertAllTags() {
            mergeTags.filter(x => x.indexOf(':') < 0).forEach(tag => {
                editor.editor.insertText(tag + ': ');
                insertMergeField(tag);
                editor.editor.insertText('\n');
            });
        }

        function openMergeFieldDialog() {
            editor.focusIn();
            dialogObj.show();
        }

        function insertMergeField(fieldName: string) {
            let fieldCode = ' MERGEFIELD  ' + fieldName.replace(/[\r\n]+/g, '');

            // date and number format; user can change it in MS Word: open .docx file, press Alt+F9, edit merge fields
            if (fieldName.indexOf('Date') > -1) {
                fieldCode += ' \\@ MM/dd/yyyy'; // month and day with leading zeros: 01/31/2000
            } else if (fieldName.indexOf('Shares') > -1) {
                fieldCode += ' \\# #,0'; // whole number with comma thousand separator: 123456.78 -> 123,457
            }

            fieldCode += '  \\* MERGEFORMAT ';

            // Tip: '\u00AB' and '\u00BB' are Double Angle Quotation Marks, MS Word uses these symbols for merge fields
            editor.editor.insertField(fieldCode, '\u00AB' + fieldName + '\u00BB');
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
            }
            let timeout: number;
            resize();
            window.addEventListener("resize", (event) => {
                window.clearTimeout(timeout);
                timeout = window.setTimeout(resize, 200);
            });
        }
    });
})();
