using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsLastProcessingInstructionEqualExtensions
    {
    public static bool IsLastProcessingInstructionEqual(this XDocument left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this XElement left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this XNode left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this XContainer left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this XmlDocument left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this XmlElement left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this XmlNode left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this string left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this StringBuilder left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this char[] left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this byte[] left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this Stream left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this MemoryStream left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this TextReader left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this FileInfo left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this Uri left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this HttpResponseMessage left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this HttpContent left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this DirectoryInfo left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this JsonDocument left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    public static bool IsLastProcessingInstructionEqual(this object left, XNode right)
        {
        return IsLastProcessingInstructionEqualPrivate(left, right);
    }

    private static bool IsLastProcessingInstructionEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Same(XmlComparisonRuntime.Last(XmlComparisonRuntime.ProcessingInstructionEntries(left)), XmlComparisonRuntime.Last(XmlComparisonRuntime.ProcessingInstructionEntries(right)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsLastProcessingInstructionEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsLastProcessingInstructionEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsLastProcessingInstructionEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsLastProcessingInstructionEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsLastProcessingInstructionEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsLastProcessingInstructionEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsLastProcessingInstructionEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsLastProcessingInstructionEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsLastProcessingInstructionEqual could not complete the requested XML operation.", exception);
        }
    }
}