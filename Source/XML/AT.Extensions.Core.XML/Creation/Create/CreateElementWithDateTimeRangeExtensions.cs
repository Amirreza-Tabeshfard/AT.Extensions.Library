using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithDateTimeRangeExtensions
    {
    public static XElement CreateElementWithDateTimeRange(this DateTime value, DateTime end, string elementName = "range")
        {
        return CreateElementWithDateTimeRangePrivate(value, end, elementName);
    }

    public static XElement CreateElementWithDateTimeRange(this DateTimeOffset value, DateTime end, string elementName = "range")
        {
        return CreateElementWithDateTimeRangePrivate(value, end, elementName);
    }

    public static XElement CreateElementWithDateTimeRange(this string value, DateTime end, string elementName = "range")
        {
        return CreateElementWithDateTimeRangePrivate(value, end, elementName);
    }

    public static XElement CreateElementWithDateTimeRange(this StringBuilder value, DateTime end, string elementName = "range")
        {
        return CreateElementWithDateTimeRangePrivate(value, end, elementName);
    }

    public static XElement CreateElementWithDateTimeRange(this object value, DateTime end, string elementName = "range")
        {
        return CreateElementWithDateTimeRangePrivate(value, end, elementName);
    }

    private static XElement CreateElementWithDateTimeRangePrivate(object? __xmlSource, DateTime end, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var value = __xmlSource is DateTime __dateTime ? __dateTime : DateTime.Parse(Convert.ToString(__xmlSource, CultureInfo.InvariantCulture)!, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); if (end < value) throw new ArgumentOutOfRangeException(nameof(end), "The range end must not precede its start."); return new XElement(elementName, new XElement("start", XmlConvert.ToString(value, XmlDateTimeSerializationMode.RoundtripKind)), new XElement("end", XmlConvert.ToString(end, XmlDateTimeSerializationMode.RoundtripKind)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithDateTimeRange was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithDateTimeRange is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithDateTimeRange.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithDateTimeRange.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithDateTimeRange.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithDateTimeRange completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithDateTimeRange.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithDateTimeRange could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithDateTimeRange could not complete the requested XML operation.", exception);
        }
    }
}