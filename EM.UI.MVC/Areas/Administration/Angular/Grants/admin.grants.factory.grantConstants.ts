namespace admin.grants {
    (function() {
        'user strict';
        angular.module('admin.grants').factory('grantConstants', fn);

        function fn(): IGrantConstants {
            return {
                stockDeuType: 'stock',
                cashDeuType: 'cash',
                baseGrantType: {
                    option: 'option',
                    award: 'award',
                    perfAward: 'performanceAward',
                    perfOption: 'performanceOption'
                },
                cancellationReason: {
                    cancellation: 'Cancellation',
                    expiration: 'Expiration',
                    performance: 'Performance',
                    termination: 'Termination'
                },
                expenseTreatments :[
                    { value: 'Accelerate', displayName: 'Accelerate' },
                    { value: 'Reverse', displayName: 'Reverse' },
                    { value: 'ContinuetoExpense', displayName: 'Continue to Expense' },
                ],
                    
                
                awardOrSecurityType: {
                    iso: 'ISO',
                    nqso: 'NQSO',
                    ssar: 'SSAR',
                    csar: 'CSAR',
                    rsa: 'RSA',
                    rsp: 'RSP',
                    rsu: 'RSU',
                    crsu: 'CRSU',
                    pssb: 'PSSB',
                    psub: 'PSUB',
                    cpsub: 'CPSUB',
                    pssm: 'PSSM',
                    psum: 'PSUM',
                    cpsum: 'CPSUM',
                    pnq: 'PNQ',
                    piu: 'PIU'
                }
            };
        };
    })();
}