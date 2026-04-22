using System;
using System.Collections.Generic;
using System.Text;

namespace MusaReport.Domain.Entities
{
    public class Category
    {
        public string Value { get; private set; }

        public Category(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Category cannot be empty");

            Value = value;
        }
    }
}
