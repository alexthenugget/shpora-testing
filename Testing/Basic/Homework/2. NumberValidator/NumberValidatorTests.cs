using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace HomeExercise.Tasks.NumberValidator;

[TestFixture]
public class NumberValidatorTests
{
    [Test, TestCaseSource(nameof(ConstructorInvalidTestCases))]
    public void Constructor_WithInvalidParameters_ThrowsArgumentException
        (int precision, int scale, bool onlyPositive)
    {
        Assert.Throws<ArgumentException>(() => new NumberValidator(precision, scale, onlyPositive));
    }
    
    [Test, TestCaseSource(nameof(ConstructorValidTestCase))]
    public void Constructor_WithValidParameters_DoesNotThrowException
        (int precision, int scale, bool onlyPositive)
    {
        Assert.DoesNotThrow(() => new NumberValidator(precision, scale, onlyPositive));
    }
    
    [Test, TestCaseSource(nameof(ScaleValidationValidTestCases))]
    public void IsValidNumber_ScaleValidation_ValidCases_ReturnsTrue
        (int precision, int scale, bool onlyPositive, string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        ClassicAssert.IsTrue(validator.IsValidNumber(number));
    }

    [Test, TestCaseSource(nameof(ScaleValidationInvalidTestCases))]
    public void IsValidNumber_ScaleValidation_InvalidCases_ReturnsFalse
        (int precision, int scale, bool onlyPositive, string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        ClassicAssert.IsFalse(validator.IsValidNumber(number));
    }

    [Test, TestCaseSource(nameof(PrecisionValidationValidTestCases))]
    public void IsValidNumber_PrecisionValidation_ValidCases_ReturnsTrue
        (int precision, int scale, bool onlyPositive, string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        ClassicAssert.IsTrue(validator.IsValidNumber(number));
    }

    [Test, TestCaseSource(nameof(PrecisionValidationInvalidTestCases))]
    public void IsValidNumber_PrecisionValidation_InvalidCases_ReturnsFalse
        (int precision, int scale, bool onlyPositive, string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        ClassicAssert.IsFalse(validator.IsValidNumber(number));
    }

    [Test, TestCaseSource(nameof(OnlyPositiveValidationValidTestCases))]
    public void IsValidNumber_OnlyPositiveValidation_ValidCases_ReturnsTrue
        (int precision, int scale, bool onlyPositive, string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        ClassicAssert.IsTrue(validator.IsValidNumber(number));
    }

    [Test, TestCaseSource(nameof(OnlyPositiveValidationInvalidTestCases))]
    public void IsValidNumber_OnlyPositiveValidation_InvalidCases_ReturnsFalse
        (int precision, int scale, bool onlyPositive, string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        ClassicAssert.IsFalse(validator.IsValidNumber(number));
    }

    [Test, TestCaseSource(nameof(FormatAndSpecialCasesValidTestCases))]
    public void IsValidNumber_FormatAndSpecialCases_ValidCases_ReturnsTrue
        (int precision, int scale, bool onlyPositive, string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        ClassicAssert.IsTrue(validator.IsValidNumber(number));
    }

    [Test, TestCaseSource(nameof(FormatAndSpecialCasesInvalidTestCases))]
    public void IsValidNumber_FormatAndSpecialCases_InvalidCases_ReturnsFalse
        (int precision, int scale, bool onlyPositive, string number)
    {
        var validator = new NumberValidator(precision, scale, onlyPositive);
        ClassicAssert.IsFalse(validator.IsValidNumber(number));
    }
    
    public static IEnumerable<TestCaseData> ConstructorValidTestCase
    {
        get
        {
            yield return new TestCaseData(1, 0, true)
                .SetName("Конструктор с верными параметрами.");
        }
    }
    
    public static IEnumerable<TestCaseData> ConstructorInvalidTestCases
    {
        get
        {
            yield return new TestCaseData(-1, 2, false)
                .SetName("Неверные параметры конструктора. Precision < 0.");
            yield return new TestCaseData(0, 0, true)
                .SetName("Неверные параметры конструктора. Precision = 0.");
            yield return new TestCaseData(1, -1, false)
                .SetName("Неверные параметры конструктора. Scale < 0.");
            yield return new TestCaseData(2, 2, true)
                .SetName("Неверные параметры конструктора. Precision = scale.");
            yield return new TestCaseData(2, 3, false)
                .SetName("Неверные параметры конструктора. Scale > precision.");
        }
    }
    
    public static IEnumerable<TestCaseData> ScaleValidationValidTestCases
    {
        get
        {
            yield return new TestCaseData(3, 2, true, "1.23")
                .SetName("Верные параметры. Дробная часть = scale.");
            yield return new TestCaseData(3, 2, true, "1.2")
                .SetName("Верные параметры. Дробная часть < scale.");
            yield return new TestCaseData(1, 0, true, "1")
                .SetName("Верные параметры. Количество цифр в дробной части = 0, scale = 0.");
        }
    }

    public static IEnumerable<TestCaseData> ScaleValidationInvalidTestCases
    {
        get
        {
            yield return new TestCaseData(17, 2, true, "0.000")
                .SetName("Неверные параметры. Количество цифр в дробной части > scale.");
        }
    }

    public static IEnumerable<TestCaseData> PrecisionValidationValidTestCases
    {
        get
        {
            yield return new TestCaseData(1, 0, false, "0")
                .SetName("Верные параметры. Precision = 1, 1 цифра в числе.");
            yield return new TestCaseData(17, 2, true, "0.0")
                .SetName("Верные параметры. Precision = 17, цифр в числе меньше.");
            yield return new TestCaseData(3, 1, true, "+1.2")
                .SetName("Верные параметры. Precision = 3, количество цифр с учетом знака 3.");
        }
    }

    public static IEnumerable<TestCaseData> PrecisionValidationInvalidTestCases
    {
        get
        {
            yield return new TestCaseData(1, 0, false, "00")
                .SetName("Неверные параметры. Precision = 1, целых цифр 2.");
            yield return new TestCaseData(3, 2, true, "00.00")
                .SetName("Неверные параметры. Precision = 3, цифр с дробной частью 4.");
            yield return new TestCaseData(3, 2, true, "+0.00")
                .SetName("Неверные параметры. Precision = 3, количество цифр с учетом знака 4.");
        }
    }

    public static IEnumerable<TestCaseData> OnlyPositiveValidationValidTestCases
    {
        get
        {
            yield return new TestCaseData(4, 2, true, "+1.23")
                .SetName("Число положительное и OnlyPositive = true. Верно.");
        }
    }

    public static IEnumerable<TestCaseData> OnlyPositiveValidationInvalidTestCases
    {
        get
        {
            yield return new TestCaseData(4, 2, true, "-1.23")
                .SetName("Число отрицательное и OnlyPositive = true. Неверно.");
        }
    }

    public static IEnumerable<TestCaseData> FormatAndSpecialCasesValidTestCases
    {
        get
        {
            yield return new TestCaseData(3, 1, false, "-1.2")
                .SetName("Верный формат. Число с разделителем - точкой.");
            yield return new TestCaseData(3, 1, false, "1,2")
                .SetName("Верный формат. Число с разделителем - запятой.");
        }
    }

    public static IEnumerable<TestCaseData> FormatAndSpecialCasesInvalidTestCases
    {
        get
        {
            yield return new TestCaseData(3, 2, true, "+-12.3")
                .SetName("Неверный формат. Двойной знак.");
            yield return new TestCaseData(1, 0, false, "")
                .SetName("Неверный формат. Пустая строка.");
            yield return new TestCaseData(1, 0, false, null)
                .SetName("Неверный формат. Null строка.");
            yield return new TestCaseData(3, 2, true, "a.sd")
                .SetName("Неверный формат. Строка, не состоящая из цифр.");
        }
    }
}