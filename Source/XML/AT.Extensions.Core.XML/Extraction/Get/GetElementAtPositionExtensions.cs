using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementAtPositionExtensions
    {
    public static XElement? GetElementAtPosition(this XDocument source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this XElement source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this XNode source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this XContainer source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this XmlDocument source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this XmlElement source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this XmlNode source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this string source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this StringBuilder source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this char[] source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this byte[] source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this Stream source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this MemoryStream source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this TextReader source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this FileInfo source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this Uri source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this HttpResponseMessage source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this HttpContent source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this DirectoryInfo source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this JsonDocument source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    public static XElement? GetElementAtPosition(this object source, int position)
        {
        return GetElementAtPositionPrivate(source, position);
    }

    private static XElement? GetElementAtPositionPrivate(object? __xmlSource, int position)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return position < 0 ? null : XmlExtensionRuntime.AllElements(source).ElementAtOrDefault(position);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementAtPosition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementAtPosition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementAtPosition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementAtPosition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementAtPosition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementAtPosition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementAtPosition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementAtPosition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementAtPosition could not complete the requested XML operation.", exception);
        }
    }
}