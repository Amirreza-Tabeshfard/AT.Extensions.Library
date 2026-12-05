using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GroupElementsByNameExtensions
    {
    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this XDocument source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this XElement source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this XNode source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this XContainer source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this XmlDocument source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this XmlElement source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this XmlNode source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this string source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this StringBuilder source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this char[] source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this byte[] source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this Stream source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this MemoryStream source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this TextReader source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this FileInfo source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this Uri source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this HttpResponseMessage source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this HttpContent source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this DirectoryInfo source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this JsonDocument source)
        {
        return GroupElementsByNamePrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> GroupElementsByName(this object source)
        {
        return GroupElementsByNamePrivate(source);
    }

    private static IEnumerable<IGrouping<string, XElement>> GroupElementsByNamePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).GroupBy(__LocalFunction0, StringComparer.OrdinalIgnoreCase).ToList();

            String __LocalFunction0(XElement e)
                {
            return e.Name.LocalName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GroupElementsByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GroupElementsByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GroupElementsByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GroupElementsByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GroupElementsByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GroupElementsByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GroupElementsByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GroupElementsByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GroupElementsByName could not complete the requested XML operation.", exception);
        }
    }
}