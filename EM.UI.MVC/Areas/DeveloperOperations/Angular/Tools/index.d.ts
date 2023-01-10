interface INotificationEmailSandbox {
    emailBody: string,
    emailId: number,
    emailSubject: string,
    sentAt: Date,
    sentFrom: string,
    sentTo: string,
}

interface IReleaseQueueItem {
    companyId: number,
    companyName: string,
    createDateTime: Date,
    entityId: number,
    linkType?: admin.documentManagement.recipients.RecipientLinkType,
    packageId: number,
    packageName: string,
    packageType: admin.documentManagement.documentPackages.PackageType,
    packageTypeDisplay: string,
    rank: number,
    recipientDynamicType: admin.documentManagement.recipients.RecipientDynamicType,
    roleId: number,
    status: string,
    statusDateTime: Date,
    userId: number,
}