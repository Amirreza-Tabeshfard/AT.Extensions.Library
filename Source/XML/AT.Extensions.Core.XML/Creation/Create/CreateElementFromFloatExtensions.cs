using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementFromFloatExtensions
    {
    public static XElement CreateElementFromFloat(this double value, string elementName = "value")
        {
        return CreateElementFromFloatPrivate(value, elementName);
    }

    public static XElement CreateElementFromFloat(this string value, string elementName = "value")
        {
        return CreateElementFromFloatPrivate(value, elementName);
    }

    public static XElement CreateElementFromFloat(this StringBuilder value, string elementName = "value")
        {
        return CreateElementFromFloatPrivate(value, elementName);
    }

    public static XElement CreateElementFromFloat(this object value, string elementName = "value")
        {
        return CreateElementFromFloatPrivate(value, elementName);
    }

    public static XElement CreateElementFromFloat(this decimal value, string elementName = "value")
        {
        return CreateElementFromFloatPrivate(value, elementName);
    }

    public static XElement CreateElementFromFloat(this float value, string elementName = "value")
        {
        return CreateElementFromFloatPrivate(value, elementName);
    }

    public static XElement CreateElementFromFloat(this int value, string elementName = "value")
        {
        return CreateElementFromFloatPrivate(value, elementName);
    }

    public static XElement CreateElementFromFloat(this long value, string elementName = "value")
        {
        return CreateElementFromFloatPrivate(value, elementName);
    }

    private static XElement CreateElementFromFloatPrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var value = Convert.ToDouble(__xmlSource, CultureInfo.InvariantCulture);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (!double.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value)); return new XElement(elementName, XmlConvert.ToString(value));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementFromFloat was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementFromFloat is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementFromFloat.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementFromFloat.", exception);
        }
        catch (UnauthorizedAccessException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("Access to a required XML resource was denied.", exception);
        }
        catch (FileNotFoundException exception) when (!String.IsNullOrWhiteSpace(exception.FileName))
            {
            throw new InvalidOperationException("A required XML source file could not be found.", exception);
        }
        catch (IOException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("An input or output operation failed during CreateElementFromFloat.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementFromFloat completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementFromFloat.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementFromFloat could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementFromFloat could not complete the requested XML operation.", exception);
        }
    }
}