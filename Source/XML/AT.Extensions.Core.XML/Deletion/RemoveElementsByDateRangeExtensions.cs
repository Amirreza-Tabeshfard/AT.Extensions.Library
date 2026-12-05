using System.Globalization;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementsByDateRangeExtensions
    {
    public static XDocument RemoveElementsByDateRange(this XDocument source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this XElement source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this XNode source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this XContainer source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this XmlDocument source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this XmlElement source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this XmlNode source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this string source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this StringBuilder source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this char[] source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this byte[] source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this Stream source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this MemoryStream source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this TextReader source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this FileInfo source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this Uri source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this HttpResponseMessage source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this HttpContent source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this DirectoryInfo source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this JsonDocument source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    public static XDocument RemoveElementsByDateRange(this object source, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        return RemoveElementsByDateRangePrivate(source, dateAttributeName, startDate, endDate);
    }

    private static XDocument RemoveElementsByDateRangePrivate(object? __xmlSource, string dateAttributeName, DateTime startDate, DateTime endDate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Remove();
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return DateTime.TryParse(e.Attribute(dateAttributeName)?.Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var date) && date >= startDate && date <= endDate;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementsByDateRange was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementsByDateRange is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementsByDateRange.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementsByDateRange.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementsByDateRange.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementsByDateRange completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementsByDateRange.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementsByDateRange could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementsByDateRange could not complete the requested XML operation.", exception);
        }
    }
}