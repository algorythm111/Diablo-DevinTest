namespace admin.status {
    export const statusModule = angular.module("admin.status",
            [
                "tokenmgmt", "gateway", "ngResource", "ngAnimate", "treasure-overlay-spinner",
                "ui.router", "ui.bootstrap", "ngStorage", "account", "ngAria", "util", "checklist-model", 
                "jcs-autoValidate", "uic", "userprofile", "angular-confirm", "ngSanitize", "ngCsv",
                "md.time.picker", "ngMaterial"
            ])
        .config(
            [
                "$mdThemingProvider",
                ($mdThemingProvider: any): void => {
                    // #0052C2, baml color
                    $mdThemingProvider.definePalette("baml",
                        {
                            '50': "#e3f2fd",
                            '100': "#bbdefb",
                            '200': "#90caf9",
                            '300': "#64b5f6",
                            '400': "#42a5f5",
                            '500': "#2196f3", // #2196f3
                            '600': "#0052C2", // #1e88e5
                            '700': "#003fac", // #1976d2
                            '800': "#0035a0", // #1565c0
                            '900': "#00238d", // #0d47a1
                            'A100': "#82b1ff", // #edd9b0
                            'A200': "#448aff", // #e2c17d
                            'A400': "#3d5afe", // #d199s8
                            'A700': "#304ffe", // #c27100
                            'contrastDefaultColor': "light",
                            'contrastDarkColors': "50 100 200 300 400 A100",
                            'contrastStrongLightColors': "500 600 700 A200 A400 A700"
                        });

                    $mdThemingProvider.theme("default")
                        .primaryPalette("baml",
                            {
                                'default':
                                    "600", // by default use shade 400 from the certent palette for primary intentions
                                'hue-1': "200", // use shade 100 for the <code>md-hue-1</code> class
                                'hue-2': "700", // use shade 600 for the <code>md-hue-2</code> class
                                'hue-3': "A200" // use shade A100 for the <code>md-hue-3</code> class
                            });
                }
            ]
        );

    $(() => {
        angular.bootstrap(document.getElementById("admin.status"), ["admin.status"]);
    });
}
