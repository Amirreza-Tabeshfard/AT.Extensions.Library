using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsProcessingInstructionExistenceEqualExtensions
    {
    public static bool IsProcessingInstructionExistenceEqual(this XDocument left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this XElement left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this XNode left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this XContainer left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this XmlDocument left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this XmlElement left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this XmlNode left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this string left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this StringBuilder left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this char[] left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this byte[] left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this Stream left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this MemoryStream left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this TextReader left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this FileInfo left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this Uri left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this HttpResponseMessage left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this HttpContent left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this DirectoryInfo left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this JsonDocument left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    public static bool IsProcessingInstructionExistenceEqual(this object left, XNode right)
        {
        return IsProcessingInstructionExistenceEqualPrivate(left, right);
    }

    private static bool IsProcessingInstructionExistenceEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.ProcessingInstructions(left).Any() == XmlComparisonRuntime.ProcessingInstructions(right).Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsProcessingInstructionExistenceEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsProcessingInstructionExistenceEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsProcessingInstructionExistenceEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsProcessingInstructionExistenceEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsProcessingInstructionExistenceEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsProcessingInstructionExistenceEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsProcessingInstructionExistenceEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsProcessingInstructionExistenceEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsProcessingInstructionExistenceEqual could not complete the requested XML operation.", exception);
        }
    }
}