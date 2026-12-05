using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareSortedProcessingInstructionsExtensions
    {
    public static bool CompareSortedProcessingInstructions(this XDocument left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this XElement left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this XNode left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this XContainer left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this XmlDocument left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this XmlElement left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this XmlNode left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this string left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this StringBuilder left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this char[] left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this byte[] left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this Stream left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this MemoryStream left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this TextReader left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this FileInfo left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this Uri left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this HttpResponseMessage left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this HttpContent left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this DirectoryInfo left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this JsonDocument left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    public static bool CompareSortedProcessingInstructions(this object left, XNode right)
        {
        return CompareSortedProcessingInstructionsPrivate(left, right);
    }

    private static bool CompareSortedProcessingInstructionsPrivate(object? __xmlSource, XNode right)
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
            throw new InvalidOperationException("A required argument for CompareSortedProcessingInstructions was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareSortedProcessingInstructions is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareSortedProcessingInstructions.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareSortedProcessingInstructions.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareSortedProcessingInstructions.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareSortedProcessingInstructions completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareSortedProcessingInstructions.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareSortedProcessingInstructions could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareSortedProcessingInstructions could not complete the requested XML operation.", exception);
        }
    }
}