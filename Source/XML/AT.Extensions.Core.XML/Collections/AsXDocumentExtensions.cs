using System.Collections.ObjectModel;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class AsXDocumentExtensions
    {
    public static XDocument AsXDocument(this IEnumerable<XElement> source)
        {
        return AsXDocumentPrivate(source);
    }

    public static XDocument AsXDocument(this List<XElement> source)
        {
        return AsXDocumentPrivate(source);
    }

    public static XDocument AsXDocument(this XElement[] source)
        {
        return AsXDocumentPrivate(source);
    }

    public static XDocument AsXDocument(this ReadOnlyCollection<XElement> source)
        {
        return AsXDocumentPrivate(source);
    }

    public static XDocument AsXDocument(this XDocument source)
        {
        return AsXDocumentPrivate(source);
    }

    public static XDocument AsXDocument(this XElement source)
        {
        return AsXDocumentPrivate(source);
    }

    public static XDocument AsXDocument(this XContainer source)
        {
        return AsXDocumentPrivate(source);
    }

    public static XDocument AsXDocument(this XmlDocument source)
        {
        return AsXDocumentPrivate(source);
    }

    public static XDocument AsXDocument(this XmlNode source)
        {
        return AsXDocumentPrivate(source);
    }

    public static XDocument AsXDocument(this string source)
        {
        return AsXDocumentPrivate(source);
    }

    public static XDocument AsXDocument(this object source)
        {
        return AsXDocumentPrivate(source);
    }

    private static XDocument AsXDocumentPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as IEnumerable<XElement>;
            if (source is null)
                {
                if (__xmlSource is XElement __element) source = new XElement[] { __element };
                else source = XmlExtensionRuntime.ToDocument(__xmlSource).Descendants();
            }
            ArgumentNullException.ThrowIfNull(source);
            return new XDocument(new XElement("root", source.Select(__LocalFunction0)));

            XElement __LocalFunction0(XElement e)
                {
            return new XElement(e);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AsXDocument was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AsXDocument is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AsXDocument.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AsXDocument.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AsXDocument.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AsXDocument completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AsXDocument.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AsXDocument could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AsXDocument could not complete the requested XML operation.", exception);
        }
    }
}