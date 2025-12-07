using KakuCms.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KakuCms.Domain.Entities.Settings
{
    public class SiteSetting : AuditableEntity, IAggregateRoot
    {
        private SiteSetting() { }

        public SiteSetting(string key, string value, string? group = null)
        {
            Id = Guid.NewGuid();
            Key = key;
            Value = value;
            Group = group;
        }

        public string Key { get; private set; }
        public string Value { get; private set; }
        public string? Group { get; private set; }

        public void UpdateValue(string value) => Value = value;
    }
}
