using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;

namespace EM.Tests.Helpers
{
    internal class FilterData<T> : IXunitSerializable
    {
        public string TestName { get; set; }
        public Dictionary<string, List<string>> Filter { get; set; }
        public List<T> Data { get; set; }
        public List<T> Expected { get; set; }

        public void Deserialize(IXunitSerializationInfo info)
        {
            this.TestName = info.GetValue<string>(nameof(TestName));
            this.Filter = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(info.GetValue<string>(nameof(Filter)));
            this.Data = JsonConvert.DeserializeObject<List<T>>(info.GetValue<string>(nameof(Data)));
            this.Expected = JsonConvert.DeserializeObject<List<T>>(info.GetValue<string>(nameof(Expected)));
        }

        public void Serialize(IXunitSerializationInfo info)
        {
            info.AddValue(nameof(TestName), this.TestName);
            info.AddValue(nameof(Filter), JsonConvert.SerializeObject(this.Filter));
            info.AddValue(nameof(Data), JsonConvert.SerializeObject(this.Data));
            info.AddValue(nameof(Expected), JsonConvert.SerializeObject(this.Expected));
        }

        public override string ToString()
        {
            return this.TestName;
        }
    }
}
