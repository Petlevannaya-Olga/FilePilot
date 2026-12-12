using FilePilot.Core.Exceptions;
using FilePilot.Core.Policies.Connections;

namespace FilePilot.UnitTests.Core;

public sealed class ConnectionAddressPolicyTests
{
    // =========================================================
    // NoWhitespaceConnectionAddressPolicy
    // =========================================================

    // Проверяем, что адрес без пробельных символов
    // успешно проходит проверку.
    [Theory]
    [InlineData("C:/Users")]
    [InlineData("D:/Documents")]
    [InlineData("/home/user")]
    [InlineData("C:/MyDocuments")]
    [InlineData("C:/My-Documents")]
    public void Validate_WithoutWhitespace_DoesNotThrow(
        string address)
    {
        // Arrange
        var policy = new NoWhitespaceConnectionAddressPolicy();

        // Act
        var exception = Record.Exception(
            () => policy.Validate(address));

        // Assert
        Assert.Null(exception);
    }

    // Проверяем запрет пробелов в разных частях адреса.
    [Theory]
    [InlineData("C:/My Documents")]
    [InlineData(" C:/Users")]
    [InlineData("C:/Users ")]
    [InlineData("C:/My  Documents")]
    public void Validate_WithSpaces_ThrowsInvalidConnectionAddressException(
        string address)
    {
        // Arrange
        var policy = new NoWhitespaceConnectionAddressPolicy();

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(
            () => policy.Validate(address));
    }

    // Проверяем запрет других пробельных символов.
    // char.IsWhiteSpace учитывает не только обычные пробелы.
    [Theory]
    [InlineData("C:/My\tDocuments")]
    [InlineData("C:/My\nDocuments")]
    [InlineData("C:/My\rDocuments")]
    [InlineData("C:/My\u00A0Documents")]
    public void Validate_WithOtherWhitespace_ThrowsInvalidConnectionAddressException(
        string address)
    {
        // Arrange
        var policy = new NoWhitespaceConnectionAddressPolicy();

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(
            () => policy.Validate(address));
    }

    // Проверяем адрес, состоящий только
    // из пробельных символов.
    [Theory]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Validate_WithOnlyWhitespace_ThrowsInvalidConnectionAddressException(
        string address)
    {
        // Arrange
        var policy = new NoWhitespaceConnectionAddressPolicy();

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(
            () => policy.Validate(address));
    }

    // Проверяем пустую строку.
    // Политика отвечает только за пробельные символы.
    // Проверка обязательности адреса выполняется фабрикой.
    [Fact]
    public void Validate_WithEmptyAddress_DoesNotThrow()
    {
        // Arrange
        var policy = new NoWhitespaceConnectionAddressPolicy();

        // Act
        var exception = Record.Exception(
            () => policy.Validate(string.Empty));

        // Assert
        Assert.Null(exception);
    }

    // Проверяем защиту от передачи null.
    [Fact]
    public void Validate_WithNullAddress_ThrowsArgumentNullException()
    {
        // Arrange
        var policy = new NoWhitespaceConnectionAddressPolicy();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => policy.Validate(null!));
    }

    // =========================================================
    // ForbiddenCharactersConnectionAddressPolicy
    // =========================================================

    // Проверяем, что адрес без запрещённых символов
    // успешно проходит проверку.
    [Theory]
    [InlineData("C:/Users")]
    [InlineData("C:/My Documents")]
    [InlineData("/home/user")]
    [InlineData("D:/Documents")]
    public void Validate_WithoutForbiddenCharacters_DoesNotThrow(
        string address)
    {
        // Arrange
        var policy = new ForbiddenCharactersConnectionAddressPolicy(
            '*', '?', '|');

        // Act
        var exception = Record.Exception(
            () => policy.Validate(address));

        // Assert
        Assert.Null(exception);
    }

    // Проверяем каждый из запрещённых символов.
    [Theory]
    [InlineData("C:/Users*")]
    [InlineData("C:/Users?")]
    [InlineData("C:/Users|")]
    public void Validate_WithForbiddenCharacter_ThrowsInvalidConnectionAddressException(
        string address)
    {
        // Arrange
        var policy = new ForbiddenCharactersConnectionAddressPolicy(
            '*', '?', '|');

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(
            () => policy.Validate(address));
    }

    // Проверяем обнаружение запрещённого символа
    // независимо от его позиции в строке.
    [Theory]
    [InlineData("*C:/Users")]
    [InlineData("C:/Us*ers")]
    [InlineData("C:/Users*")]
    public void Validate_WithForbiddenCharacterAtAnyPosition_ThrowsInvalidConnectionAddressException(
        string address)
    {
        // Arrange
        var policy = new ForbiddenCharactersConnectionAddressPolicy(
            '*');

        // Act & Assert
        Assert.Throws<InvalidConnectionAddressException>(
            () => policy.Validate(address));
    }

    // Проверяем, что сообщение исключения содержит
    // первый обнаруженный запрещённый символ.
    [Fact]
    public void Validate_WithMultipleForbiddenCharacters_ReportsFirstCharacter()
    {
        // Arrange
        var policy = new ForbiddenCharactersConnectionAddressPolicy(
            '*', '?', '|');

        var address = "C:/Users?/Documents*";

        // Act
        var exception = Assert.Throws<InvalidConnectionAddressException>(
            () => policy.Validate(address));

        // Assert
        Assert.Contains("'?'", exception.Message);
    }

    // Проверяем, что политика не запрещает символы,
    // отсутствующие в её конфигурации.
    [Fact]
    public void Validate_WithUnrestrictedCharacters_DoesNotThrow()
    {
        // Arrange
        var policy = new ForbiddenCharactersConnectionAddressPolicy(
            '#');

        var address = "C:/Documents@";

        // Act
        var exception = Record.Exception(
            () => policy.Validate(address));

        // Assert
        Assert.Null(exception);
    }

    // Проверяем, что при отсутствии запрещённых символов
    // политика не накладывает дополнительных ограничений.
    [Theory]
    [InlineData("C:/Users")]
    [InlineData("C:/My Documents")]
    [InlineData("C:/Users*?")]
    public void Validate_WithoutConfiguredRestrictions_DoesNotThrow(
        string address)
    {
        // Arrange
        var policy = new ForbiddenCharactersConnectionAddressPolicy();

        // Act
        var exception = Record.Exception(
            () => policy.Validate(address));

        // Assert
        Assert.Null(exception);
    }

    // Проверяем пустой адрес.
    // Пустая строка не содержит запрещённых символов.
    [Fact]
    public void Validate_WithEmptyAddressAndForbiddenCharacters_DoesNotThrow()
    {
        // Arrange
        var policy = new ForbiddenCharactersConnectionAddressPolicy(
            '*', '?');

        // Act
        var exception = Record.Exception(
            () => policy.Validate(string.Empty));

        // Assert
        Assert.Null(exception);
    }

    // Проверяем передачу null вместо адреса.
    [Fact]
    public void Validate_WithNullAddressAndForbiddenCharacters_ThrowsArgumentNullException()
    {
        // Arrange
        var policy = new ForbiddenCharactersConnectionAddressPolicy(
            '*', '?');

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => policy.Validate(null!));
    }

    // Проверяем передачу null вместо массива
    // запрещённых символов.
    [Fact]
    public void Constructor_WithNullCharacters_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => new ForbiddenCharactersConnectionAddressPolicy(null!));
    }

    // Проверяем, что изменение исходного массива
    // не влияет на конфигурацию созданной политики.
    // Конструктор должен создавать копию массива.
    [Fact]
    public void Constructor_WithCharacterArray_CreatesIndependentCopy()
    {
        // Arrange
        var characters = new[] { '*' };

        var policy = new ForbiddenCharactersConnectionAddressPolicy(
            characters);

        // Изменяем исходный массив после создания политики.
        characters[0] = '?';

        // Act
        var allowedException = Record.Exception(
            () => policy.Validate("C:/Users?"));

        // Assert
        Assert.Null(allowedException);

        Assert.Throws<InvalidConnectionAddressException>(
            () => policy.Validate("C:/Users*"));
    }
}
