using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Conversion;

public static class ConvertXmlToObservableCollectionExtensions
    {
    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this object source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this XDocument source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this XElement source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this XNode source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this XContainer source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this XmlDocument source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this XmlElement source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this XmlNode source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this string source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this StringBuilder source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this char[] source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this byte[] source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this Stream source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this MemoryStream source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this TextReader source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this FileInfo source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this DirectoryInfo source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this Uri source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this HttpResponseMessage source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this HttpContent source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this JsonDocument source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    public static ObservableCollection<XElement> ConvertXmlToObservableCollection(this IEnumerable<XElement> source)
        {
        return ConvertXmlToObservableCollectionPrivate(source);
    }

    private static ObservableCollection<XElement> ConvertXmlToObservableCollectionPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return new ObservableCollection<XElement>(XmlExtensionRuntime.AllElements(XmlExtensionRuntime.ToDocument(source)).ToList());

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ConvertXmlToObservableCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ConvertXmlToObservableCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ConvertXmlToObservableCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ConvertXmlToObservableCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ConvertXmlToObservableCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ConvertXmlToObservableCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ConvertXmlToObservableCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ConvertXmlToObservableCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ConvertXmlToObservableCollection could not complete the requested XML operation.", exception);
        }
    }
}