using System.Configuration;

namespace Transformer.Utility
{
   public static class UtilityClass
    {
        public static string GetConfig(string key)
        {
            return ConfigurationManager.AppSettings[key] ?? string.Empty;
        }

        public static bool IsPlcConnected()
        {
            return GetConfig("IsPlcConnected").Equals("Yes", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsTTP()
        {
            return GetConfig("SystemType").Equals("TTP", StringComparison.OrdinalIgnoreCase);
        }

        public static void BindComboBox<T>(ComboBox comboBox, IList<T> data, string displayMember, string valueMember)
        {
            //if (addDefaultItem)
            //{
            if (data != null && data.Any())
            {
                var list = data.ToList();

                //var defaultItem = Activator.CreateInstance<T>();

                ////typeof(T).GetProperty(displayMember)?.SetValue(defaultItem, defaultText);
                //typeof(T).GetProperty(valueMember)?.SetValue(defaultItem, 0);

                //list.Insert(0, defaultItem);
                comboBox.DataSource = list;
                //}
                //else
                //{
                //    comboBox.DataSource = data;
                //}

                comboBox.DisplayMember = displayMember;
                comboBox.ValueMember = valueMember;
                if (comboBox.Items.Count > 1)
                    comboBox.SelectedIndex = 1;
                else
                    comboBox.SelectedIndex = 0;
            }
        }
    }
}
