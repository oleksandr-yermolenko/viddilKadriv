using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace viddilKadriv
{
    public enum AppLanguage
    {
        Ukrainian,
        English
    }

    public static class Localization
    {
        public static AppLanguage CurrentLanguage { get; set; } = AppLanguage.Ukrainian;

        private static readonly (string Uk, string En)[] GenderPairs =
        {
            ("Чоловік", "Male"),
            ("Жінка", "Female")
        };

        private static readonly (string Uk, string En)[] BenefitPairs =
        {
            ("Інвалідність із зору 1 групи", "Group 1 visual disability"),
            ("Інвалідність з дитинства", "Childhood disability"),
            ("Хворий/а на гіпофізарний нанізм", "Pituitary dwarfism"),
            ("Багатодітні мати/батько", "Parent of a large family"),
            ("Учасник/ця ліквідації наслідків аварії на Чорнобильській АЕС", "Chornobyl NPP liquidator"),
            ("Постраждалий/а від наслідків аварії на Чорнобильській АЕС", "Affected by the Chornobyl NPP disaster")
        };

        private static readonly (string Uk, string En)[] ReasonPairs =
        {
            ("Пенсійний вік", "Retirement age"),
            ("Передпенсійний вік", "Pre-retirement age")
        };

        private static readonly Dictionary<string, (string Uk, string En)> Strings = new()
        {
            // Common
            ["AppTitle"] = ("Відділ кадрів", "HR Department"),
            ["Warning"] = ("Попередження", "Warning"),
            ["Error"] = ("Помилка", "Error"),
            ["Success"] = ("Успіх", "Success"),
            ["Info"] = ("Інформація", "Information"),
            ["ConfirmAction"] = ("Підтвердіть дію", "Confirm action"),
            ["ConfirmExit"] = ("Підтвердіть вихід", "Confirm exit"),
            ["None"] = ("Відсутні", "None"),
            ["JsonFilter"] = ("JSON файли (*.json)|*.json|Усі файли (*.*)|*.*", "JSON files (*.json)|*.json|All files (*.*)|*.*"),
            ["WordFilter"] = ("Word документи (*.docx)|*.docx|Усі файли (*.*)|*.*", "Word Documents (*.docx)|*.docx|All Files (*.*)|*.*"),

            // MainForm menu & buttons
            ["MenuFile"] = ("Файл", "File"),
            ["MenuNew"] = ("Створити новий", "New"),
            ["MenuOpen"] = ("Відкрити існуючий", "Open"),
            ["MenuSave"] = ("Зберегти", "Save"),
            ["MenuExit"] = ("Вихід", "Exit"),
            ["MenuLanguage"] = ("Мова", "Language"),
            ["MenuHelp"] = ("Інформація", "Help"),
            ["MenuAbout"] = ("Про програму", "About"),
            ["BtnAdd"] = ("Додати", "Add"),
            ["BtnDelete"] = ("Видалити", "Delete"),
            ["BtnEdit"] = ("Редагувати", "Edit"),
            ["BtnSearch"] = ("Пошук", "Search"),
            ["BtnResetSearch"] = ("Скинути параметри пошуку", "Reset search"),
            ["BtnStaffReduction"] = ("Скорочення штату", "Staff reduction"),

            // Table columns
            ["ColFirstName"] = ("Ім'я", "First name"),
            ["ColLastName"] = ("Прізвище", "Last name"),
            ["ColFatherName"] = ("По батькові", "Middle name"),
            ["ColDateOfBirth"] = ("Дата народження", "Date of birth"),
            ["ColGender"] = ("Стать", "Gender"),
            ["ColStatus"] = ("Посада", "Position"),
            ["ColSalary"] = ("Оклад", "Salary"),
            ["ColSalaryFull"] = ("Заробітна плата", "Salary"),
            ["ColExperience"] = ("Стаж роботи", "Experience"),
            ["ColBenefits"] = ("Пільги", "Benefits"),
            ["ColReason"] = ("Підстави для скорочення", "Reduction reason"),

            // MainForm messages
            ["MsgSelectRowToEdit"] = ("Рядок для редагування не обрано", "No row selected to edit"),
            ["MsgSelectRowToDelete"] = ("Рядок для видалення не обрано", "No row selected to delete"),
            ["MsgConfirmDelete"] = ("Видалити обраного працівника?", "Delete the selected employee?"),
            ["MsgSaveBeforeNew"] = ("Зберегти поточний список перед створенням нового?", "Save the current list before creating a new one?"),
            ["MsgSaveBeforeExit"] = ("Зберегти список перед виходом?", "Save the list before exiting?"),
            ["MsgTableEmpty"] = ("Ваша таблиця пуста", "The table is empty"),
            ["MsgFileSaved"] = ("Файл успішно збережено!", "File saved successfully!"),
            ["MsgFileSaveError"] = ("Не вдалося зберегти файл: {0}", "Failed to save file: {0}"),
            ["MsgFileNotFound"] = ("Файл не знайдено", "File not found"),
            ["MsgFileInvalid"] = ("Файл порожній або має некоректний формат.", "The file is empty or has an invalid format."),
            ["MsgDataLoaded"] = ("Дані завантажено успішно!", "Data loaded successfully!"),
            ["MsgFileOpenError"] = ("Не вдалося відкрити файл: {0}", "Failed to open file: {0}"),
            ["MsgEnterSearchQuery"] = ("Введіть запит до поля пошуку", "Please enter a search query"),
            ["MsgNothingFound"] = ("За цим запитом нікого не знайдено", "No matching employees found"),

            // Add / Edit forms
            ["AddFormTitle"] = ("Додати інформацію", "Add employee"),
            ["AddFormHeader"] = ("Додати інформацію про робітника", "Add employee information"),
            ["EditFormTitle"] = ("Редагувати інформацію", "Edit employee"),
            ["EditFormHeader"] = ("Редагувати інформацію про робітника", "Edit employee information"),
            ["SectionPersonal"] = ("Персональні дані", "Personal information"),
            ["SectionProfessional"] = ("Професійні дані", "Professional information"),
            ["LabelSalary"] = ("Заробітна плата (у грн.)", "Salary (UAH)"),
            ["LabelExperience"] = ("Стаж роботи (кількість років)", "Work experience (years)"),
            ["LabelBenefits"] = ("Пільги (за наявності)", "Benefits (if any)"),
            ["BtnBack"] = ("Назад", "Back"),
            ["BtnSave"] = ("Зберегти", "Save"),
            ["MsgDiscardChanges"] = ("Повернутися назад без збереження результату?", "Go back without saving changes?"),
            ["MsgFillAllFields"] = ("Будь ласка, заповніть всі поля.", "Please fill in all fields."),
            ["MsgFutureDob"] = ("Дата народження не може бути в майбутньому.", "Date of birth cannot be in the future."),
            ["MsgInvalidSalary"] = ("Будь ласка, введіть коректну інформацію про оклад.", "Please enter a valid salary."),
            ["MsgInvalidExperience"] = ("Будь ласка, введіть коректну інформацію про стаж роботи.", "Please enter valid work experience."),
            ["MsgEmployeeExists"] = ("Такий працівник вже існує!", "This employee already exists!"),
            ["MsgInfoSaved"] = ("Інформацію збережено успішно.", "Information saved successfully."),

            // StaffReductionForm
            ["ReductionFormTitle"] = ("Скорочення штату", "Staff reduction"),
            ["ReductionFormHeader"] = ("Скорочення штату працівників", "Staff reduction"),
            ["BtnSaveList"] = ("Зберегти список", "Save list"),
            ["MenuTemplates"] = ("Шаблони", "Templates"),
            ["MenuOrder"] = ("Наказ", "Dismissal order"),
            ["MenuMessage"] = ("Повідомлення", "Reduction notice"),
            ["MsgNoReductionCandidates"] = ("У таблиці немає працівників для скорочення", "There are no employees eligible for reduction"),
            ["DialogSaveListTitle"] = ("Збереження списку", "Save list"),
            ["DialogOrderTitle"] = ("Збереження зразку наказу про звільнення", "Save dismissal order template"),
            ["DefaultOrderFileName"] = ("Наказ про звільнення зразок.docx", "Dismissal order template.docx"),
            ["DialogMessageTitle"] = ("Збереження зразку повідомлення про скорочення", "Save reduction notice template"),
            ["DefaultMessageFileName"] = ("Повідомлення про скорочення зразок.docx", "Staff reduction notice template.docx"),
            ["ReasonRetirement"] = ("Пенсійний вік", "Retirement age"),
            ["ReasonPreRetirement"] = ("Передпенсійний вік", "Pre-retirement age"),

            // AboutForm
            ["AboutWindowTitle"] = ("Про {0}", "About {0}"),
            ["AboutVersion"] = ("Версія {0}", "Version {0}"),
            ["AboutCopyright"] = ("© 2024. Всі права захищено.", "© 2024. All rights reserved."),
            ["AboutDescription"] = (
                "Програма «Відділ кадрів» дає користувачеві можливість створювати новий список працівників, додавати до нього нових працівників, редагувати дані про вже існуючих працівників, шукати працівників у списку за певними характеристиками та вилучати дані про певних працівників.",
                "The HR Department application lets you create employee lists, add and edit employee records, search across all fields, delete records, and generate staff reduction lists based on retirement and pre-retirement criteria.")
        };

        public static string T(string key)
        {
            if (Strings.TryGetValue(key, out var pair))
            {
                return CurrentLanguage == AppLanguage.English ? pair.En : pair.Uk;
            }
            return key;
        }

        public static string T(string key, params object[] args)
        {
            return string.Format(T(key), args);
        }

        public static string[] GetGenderOptions()
        {
            return GenderPairs
                .Select(p => CurrentLanguage == AppLanguage.English ? p.En : p.Uk)
                .ToArray();
        }

        public static string[] GetBenefitOptions()
        {
            return BenefitPairs
                .Select(p => CurrentLanguage == AppLanguage.English ? p.En : p.Uk)
                .ToArray();
        }

        public static string TranslateGender(string? value, AppLanguage target)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            foreach (var (uk, en) in GenderPairs)
            {
                if (string.Equals(value, uk, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(value, en, StringComparison.OrdinalIgnoreCase))
                {
                    return target == AppLanguage.English ? en : uk;
                }
            }

            return value;
        }

        public static string TranslateBenefits(string? value, AppLanguage target)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return target == AppLanguage.English ? "None" : "Відсутні";
            }

            if (string.Equals(value, "Відсутні", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(value, "None", StringComparison.OrdinalIgnoreCase))
            {
                return target == AppLanguage.English ? "None" : "Відсутні";
            }

            string[] parts = value.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
            List<string> translated = new(parts.Length);

            foreach (string part in parts)
            {
                string trimmed = part.Trim();
                string mapped = trimmed;
                foreach (var (uk, en) in BenefitPairs)
                {
                    if (string.Equals(trimmed, uk, StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(trimmed, en, StringComparison.OrdinalIgnoreCase))
                    {
                        mapped = target == AppLanguage.English ? en : uk;
                        break;
                    }
                }
                translated.Add(mapped);
            }

            return string.Join(", ", translated);
        }

        public static string TranslateReason(string? value, AppLanguage target)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            foreach (var (uk, en) in ReasonPairs)
            {
                if (string.Equals(value, uk, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(value, en, StringComparison.OrdinalIgnoreCase))
                {
                    return target == AppLanguage.English ? en : uk;
                }
            }

            return value;
        }

        public static bool TryParseDate(string? value, out DateTime date)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                date = default;
                return false;
            }

            if (DateTime.TryParse(value, out date))
            {
                return true;
            }

            string[] formats = { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd", "MM/dd/yyyy", "M/d/yyyy" };
            return DateTime.TryParseExact(
                value.Trim(),
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date);
        }

        public static void TranslateTableData(DataTable table, AppLanguage target)
        {
            foreach (DataRow row in table.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                {
                    continue;
                }

                if (table.Columns.Contains("Gender"))
                {
                    row["Gender"] = TranslateGender(row["Gender"]?.ToString(), target);
                }

                if (table.Columns.Contains("Benefits"))
                {
                    row["Benefits"] = TranslateBenefits(row["Benefits"]?.ToString(), target);
                }

                if (table.Columns.Contains("Reason"))
                {
                    row["Reason"] = TranslateReason(row["Reason"]?.ToString(), target);
                }
            }
        }
    }
}
