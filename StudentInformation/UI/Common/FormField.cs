using System;
using System.Collections.Generic;

namespace StudentInformation.UI.Common
{
    internal enum FieldKind
    {
        Text,
        Multiline,
        Integer,
        Decimal,
        Date,
        Time,
        Check,
        Choice
    }

    internal sealed class FieldChoice
    {
        public FieldChoice(object value, string label)
        {
            Value = value;
            Label = label;
        }

        public object Value { get; private set; }

        public string Label { get; private set; }

        public override string ToString()
        {
            return Label;
        }
    }

    internal sealed class FormField
    {
        public FormField(string name, string label, FieldKind kind)
        {
            Name = name;
            Label = label;
            Kind = kind;
            MaxLength = 200;
            Minimum = 0m;
            Maximum = 1000000m;
            DecimalPlaces = 0;
            Choices = new List<FieldChoice>();
        }

        public string Name { get; private set; }

        public string Label { get; private set; }

        public FieldKind Kind { get; private set; }

        public bool Required { get; set; }

        /// <summary>Masks the editor input, used for passwords.</summary>
        public bool Secret { get; set; }

        public string Placeholder { get; set; }

        public string HelpText { get; set; }

        public object Value { get; set; }

        public int MaxLength { get; set; }

        public decimal Minimum { get; set; }

        public decimal Maximum { get; set; }

        public int DecimalPlaces { get; set; }

        public IList<FieldChoice> Choices { get; private set; }

        /// <summary>
        /// Optional custom validation. Return null when the value is valid, or
        /// a message describing the fix.
        /// </summary>
        public Func<object, string> Validate { get; set; }

        public FormField AddChoices(IEnumerable<FieldChoice> choices)
        {
            foreach (FieldChoice choice in choices)
            {
                Choices.Add(choice);
            }

            return this;
        }
    }
}
