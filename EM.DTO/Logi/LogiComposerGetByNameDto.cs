using System.Collections.Generic;

namespace EM.DTO.Logi
{
    public class LogiComposerGetByNameDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class ComposerByName
    {
        public List<LogiComposerGetByNameDto> Content { get; set; }
    }
}
