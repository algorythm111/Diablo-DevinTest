(function() {
    'user strict';
    window.angular.module('admin.grants').factory('grantConstants', fn);
    function fn() {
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
                expiration: 'Expiration',
                termination: 'Termination',
                performance: 'Performance'
            },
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
                pnq: 'PNQ'
            }
        };
    };
})();