namespace EM.DTO.FieldLevelRestriction.Enums
{
    //public enum MaskingSetting
    //{
    //    PersonalInfo = 11,
    //    Status = 12,
    //    ParticipantLevelUDF = 13,
    //    ParticipantAttribute = 14,
    //    Name = 82,
    //}
    public struct MaskingSetting
    {
        public struct ProfileNode
        {
            public const int Profile = 10;
            public struct PersonalInfoNode
            {
                public const int PersonalInfo = 11;
                public const int Status = 12;
                public const int ParticipantLevelUDF = 13;
                public const int ParticipantAttribute = 14;
                public struct NameNode
                {
                    public const int Name = 82;
                }
            }

        }

    }
}
