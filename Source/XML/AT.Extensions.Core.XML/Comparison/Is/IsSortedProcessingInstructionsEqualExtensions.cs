using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsSortedProcessingInstructionsEqualExtensions
    {
    public static bool IsSortedProcessingInstructionsEqual(this XDocument left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this XElement left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this XNode left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this XContainer left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this XmlDocument left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this XmlElement left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this XmlNode left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this string left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this StringBuilder left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this char[] left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this byte[] left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this Stream left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this MemoryStream left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this TextReader left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this FileInfo left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this Uri left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this HttpResponseMessage left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this HttpContent left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this DirectoryInfo left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this JsonDocument left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    public static bool IsSortedProcessingInstructionsEqual(this object left, XNode right)
        {
        return IsSortedProcessingInstructionsEqualPrivate(left, right);
    }

    private static bool IsSortedProcessingInstructionsEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSortedSequence(XmlComparisonRuntime.ProcessingInstructionEntries(left), XmlComparisonRuntime.ProcessingInstructionEntries(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsSortedProcessingInstructionsEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsSortedProcessingInstructionsEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsSortedProcessingInstructionsEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsSortedProcessingInstructionsEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsSortedProcessingInstructionsEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsSortedProcessingInstructionsEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsSortedProcessingInstructionsEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsSortedProcessingInstructionsEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsSortedProcessingInstructionsEqual could not complete the requested XML operation.", exception);
        }
    }
}