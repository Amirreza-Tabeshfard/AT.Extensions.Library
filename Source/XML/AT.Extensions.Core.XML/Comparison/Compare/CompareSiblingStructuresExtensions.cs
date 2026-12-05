using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareSiblingStructuresExtensions
    {
    public static bool CompareSiblingStructures(this XDocument left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this XElement left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this XNode left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this XContainer left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this XmlDocument left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this XmlElement left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this XmlNode left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this string left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this StringBuilder left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this char[] left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this byte[] left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this Stream left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this MemoryStream left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this TextReader left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this FileInfo left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this Uri left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this HttpResponseMessage left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this HttpContent left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this DirectoryInfo left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this JsonDocument left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    public static bool CompareSiblingStructures(this object left, XNode right)
        {
        return CompareSiblingStructuresPrivate(left, right);
    }

    private static bool CompareSiblingStructuresPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.SiblingEntries(left), XmlComparisonRuntime.SiblingEntries(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareSiblingStructures was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareSiblingStructures is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareSiblingStructures.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareSiblingStructures.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareSiblingStructures.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareSiblingStructures completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareSiblingStructures.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareSiblingStructures could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareSiblingStructures could not complete the requested XML operation.", exception);
        }
    }
}