namespace EM.DTO.Logi.Enums
{
    public enum LogiPrivilegeTraits
    {
        None = 0,
        GrantedToStandardUsersByDefault = 1,
        GrantedToPowerUsersByDefault = 2,
        GrantedToDevelopersByDefault = 4,
        ModifiesData = 8,
        GrantedToEveryoneByDefault = 7
    }
}
