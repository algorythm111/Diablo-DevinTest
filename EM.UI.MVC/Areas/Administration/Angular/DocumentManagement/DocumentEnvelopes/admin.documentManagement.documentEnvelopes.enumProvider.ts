namespace admin.documentManagement.documentEnvelopes {
    (function () {
        let enumProvider: IEnumProvider = {
            envelopeStatus: {
                [EnvelopeStatus.Completed]: {
                    description: "Completed",
                    enum: EnvelopeStatus.Completed
                },
                [EnvelopeStatus.Declined]: {
                    description: "Declined",
                    enum: EnvelopeStatus.Declined
                },
                [EnvelopeStatus.Error]: {
                    description: "Error",
                    enum: EnvelopeStatus.Error
                },
                [EnvelopeStatus.Invalid]: {
                    description: "Invalid",
                    enum: EnvelopeStatus.Invalid
                },
                [EnvelopeStatus.Pending]: {
                    description: "Pending",
                    enum: EnvelopeStatus.Pending
                },
                [EnvelopeStatus.Processing]: {
                    description: "Processing",
                    enum: EnvelopeStatus.Processing
                },
                [EnvelopeStatus.Released]: {
                    description: "Released",
                    enum: EnvelopeStatus.Released
                },
                [EnvelopeStatus.Voided]: {
                    description: "Voided",
                    enum: EnvelopeStatus.Voided
                },
                [EnvelopeStatus.WaitingForOthers]: {
                    description: "Waiting For Others",
                    enum: EnvelopeStatus.WaitingForOthers
                },
            }
        };

        angular.module("admin.documentManagement.documentEnvelopes")
            .value("admin.documentManagement.documentEnvelopes.enumProvider", enumProvider);
    })();
}