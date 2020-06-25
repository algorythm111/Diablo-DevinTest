using EM.BusinessLogic.Equityholders.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Translators
{
    public interface IEquityHolderEnumTranslator
    {
        EquityHolderStatus TranslateEquityHolderStatus(string code);
        string TranslateEquityHolderStatus(EquityHolderStatus code);

        EquityHolderRelationship TranslateEquityHolderRelationship(string code);
        string TranslateEquityHolderRelationship(EquityHolderRelationship code);
    }
}
