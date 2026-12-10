using System;
using System.Collections.Generic;
using System.Data;

namespace StudentInformation.UI.Common
{
    internal static class ChoiceHelper
    {
        public static IList<FieldChoice> FromTable(DataTable table, string noneLabel)
        {
            List<FieldChoice> choices = new List<FieldChoice>();

            if (noneLabel != null)
            {
                choices.Add(new FieldChoice(null, noneLabel));
            }

            if (table != null)
            {
                foreach (DataRow row in table.Rows)
                {
                    choices.Add(new FieldChoice(
                        Convert.ToInt32(row["Id"]),
                        Convert.ToString(row["Label"])));
                }
            }

            return choices;
        }

        public static IList<FieldChoice> FromStrings(params string[] values)
        {
            List<FieldChoice> choices = new List<FieldChoice>();

            foreach (string value in values)
            {
                choices.Add(new FieldChoice(value, value));
            }

            return choices;
        }
    }
}
