using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsProcessingInstructionNamesEqualExtensions
    {
    public static bool IsProcessingInstructionNamesEqual(this XDocument left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this XElement left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this XNode left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this XContainer left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this XmlDocument left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this XmlElement left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this XmlNode left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this string left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this StringBuilder left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this char[] left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this byte[] left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this Stream left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this MemoryStream left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this TextReader left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this FileInfo left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this Uri left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this HttpResponseMessage left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this HttpContent left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this DirectoryInfo left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this JsonDocument left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionNamesEqual(this object left, XNode right)
        {
        return IsProcessingInstructionNamesEqualPrivate(left, right);
    }

    private static bool IsProcessingInstructionNamesEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.ProcessingInstructionNames(left), XmlComparisonRuntime.ProcessingInstructionNames(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsProcessingInstructionNamesEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsProcessingInstructionNamesEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsProcessingInstructionNamesEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsProcessingInstructionNamesEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsProcessingInstructionNamesEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsProcessingInstructionNamesEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsProcessingInstructionNamesEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsProcessingInstructionNamesEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsProcessingInstructionNamesEqual could not complete the requested XML operation.", exception);
        }
    }
}