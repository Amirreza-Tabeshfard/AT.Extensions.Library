using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithTimestampExtensions
    {
    public static XElement CreateElementWithTimestamp(this DateTime value, string elementName = "value")
        {
        return CreateElementWithTimestampPrivate(value, elementName);
    }

    public static XElement CreateElementWithTimestamp(this DateTimeOffset value, string elementName = "value")
        {
        return CreateElementWithTimestampPrivate(value, elementName);
    }

    public static XElement CreateElementWithTimestamp(this string value, string elementName = "value")
        {
        return CreateElementWithTimestampPrivate(value, elementName);
    }

    public static XElement CreateElementWithTimestamp(this StringBuilder value, string elementName = "value")
        {
        return CreateElementWithTimestampPrivate(value, elementName);
    }

    public static XElement CreateElementWithTimestamp(this object value, string elementName = "value")
        {
        return CreateElementWithTimestampPrivate(value, elementName);
    }

    private static XElement CreateElementWithTimestampPrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var value = __xmlSource is DateTime __dateTime ? __dateTime : DateTime.Parse(Convert.ToString(__xmlSource, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); return new XElement(elementName, XmlConvert.ToString(value, XmlDateTimeSerializationMode.RoundtripKind));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithTimestamp was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithTimestamp is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithTimestamp.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithTimestamp.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithTimestamp.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithTimestamp completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithTimestamp.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithTimestamp could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithTimestamp could not complete the requested XML operation.", exception);
        }
    }
}