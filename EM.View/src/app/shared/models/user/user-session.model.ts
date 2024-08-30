export class UserSession {

    constructor(
        loginId: string,
        suid: string,
        userEmail: string,
        userId: number
    ) {
        this.loginId = loginId;
        this.suid = suid;
        this.userEmail = userEmail;
        this.userId = userId;
    }

    loginId: string;
    suid: string;
    userEmail: string;
    userId: number;
}