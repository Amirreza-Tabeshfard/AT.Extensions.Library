using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class SplitElementsIntoGroupsExtensions
    {
    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this XDocument source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this XElement source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this XNode source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this XContainer source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this XmlDocument source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this XmlElement source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this XmlNode source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this string source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this StringBuilder source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this char[] source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this byte[] source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this Stream source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this MemoryStream source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this TextReader source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this FileInfo source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this Uri source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this HttpResponseMessage source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this HttpContent source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this DirectoryInfo source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this JsonDocument source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    public static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroups(this object source)
        {
        return SplitElementsIntoGroupsPrivate(source);
    }

    private static IEnumerable<IGrouping<string, XElement>> SplitElementsIntoGroupsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).GroupBy(__LocalFunction0, StringComparer.OrdinalIgnoreCase);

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
            throw new InvalidOperationException("A required argument for SplitElementsIntoGroups was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to SplitElementsIntoGroups is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for SplitElementsIntoGroups.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for SplitElementsIntoGroups.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during SplitElementsIntoGroups.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before SplitElementsIntoGroups completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by SplitElementsIntoGroups.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation SplitElementsIntoGroups could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("SplitElementsIntoGroups could not complete the requested XML operation.", exception);
        }
    }
}