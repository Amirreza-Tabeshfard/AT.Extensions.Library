using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToCollectionViewExtensions
    {
    public static List<XElement> ConvertXmlToCollectionView(this object source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this XDocument source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this XElement source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this XNode source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this XContainer source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this XmlDocument source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this XmlElement source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this XmlNode source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this string source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this StringBuilder source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this char[] source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this byte[] source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this Stream source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this MemoryStream source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this TextReader source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this FileInfo source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this DirectoryInfo source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this Uri source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this HttpResponseMessage source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this HttpContent source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this JsonDocument source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    public static List<XElement> ConvertXmlToCollectionView(this IEnumerable<XElement> source)
        {
        return ConvertXmlToCollectionViewPrivate(source);
    }

    private static List<XElement> ConvertXmlToCollectionViewPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToCollectionView was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToCollectionView is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToCollectionView.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToCollectionView.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToCollectionView.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToCollectionView completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToCollectionView.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToCollectionView could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToCollectionView could not complete the requested XML operation.", exception);
        }
    }
}