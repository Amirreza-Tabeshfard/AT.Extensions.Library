using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class AddNodesExtensions
    {
    public static IEnumerable<XElement> AddNodes(this XDocument source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this XElement source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this XNode source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this XContainer source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this XmlDocument source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this XmlElement source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this XmlNode source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this string source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this StringBuilder source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this char[] source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this byte[] source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this Stream source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this MemoryStream source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this TextReader source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this FileInfo source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this Uri source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this HttpResponseMessage source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this HttpContent source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this DirectoryInfo source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this JsonDocument source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    public static IEnumerable<XElement> AddNodes(this object source, params XNode[] nodes)
        {
        return AddNodesPrivate(source, nodes);
    }

    private static IEnumerable<XElement> AddNodesPrivate(object? __xmlSource, params XNode[] nodes)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(nodes);
            var target = source is XDocument document && document.Root is not null ? document.Root : source;
            foreach (var node in nodes)
                    {
                if (node is XElement element) target.Add(new XElement(element));
                else if (node is XComment comment) target.Add(new XComment(comment.Value));
                else if (node is XCData cdata) target.Add(new XCData(cdata.Value));
                else if (node is XText text) target.Add(new XText(text.Value));
            else if (node is XProcessingInstruction instruction) target.Add(new XProcessingInstruction(instruction.Target, instruction.Data));
            }
            return XmlExtensionRuntime.AllElements(source).ToList();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AddNodes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AddNodes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AddNodes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AddNodes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AddNodes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AddNodes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AddNodes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AddNodes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AddNodes could not complete the requested XML operation.", exception);
        }
    }
}