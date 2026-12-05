using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateAgainstDtdExtensions
    {
    public static bool ValidateAgainstDtd(this object source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this XDocument source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this XElement source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this XNode source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this XContainer source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this XmlDocument source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this XmlElement source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this XmlNode source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this string source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this StringBuilder source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this char[] source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this byte[] source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this Stream source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this MemoryStream source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this TextReader source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this FileInfo source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this DirectoryInfo source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this Uri source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this HttpResponseMessage source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this HttpContent source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this JsonDocument source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    public static bool ValidateAgainstDtd(this IEnumerable<XElement> source)
        {
        return ValidateAgainstDtdPrivate(source);
    }

    private static bool ValidateAgainstDtdPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            try
                    {
                var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Parse, ValidationType = ValidationType.DTD, XmlResolver = null };
                using var textReader = new StringReader(XmlExtensionRuntime.ToXmlString(source));
                using var reader = XmlReader.Create(textReader, settings);
                while (reader.Read()) { }
            return true;
            }
            catch (XmlException) { return false; }

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateAgainstDtd was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateAgainstDtd is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateAgainstDtd.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateAgainstDtd.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateAgainstDtd.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateAgainstDtd completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateAgainstDtd.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateAgainstDtd could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateAgainstDtd could not complete the requested XML operation.", exception);
        }
    }
}