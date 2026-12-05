using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualAnyProcessingInstructionExtensions
    {
    public static bool EqualAnyProcessingInstruction(this XDocument left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this XElement left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this XNode left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this XContainer left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this XmlDocument left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this XmlElement left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this XmlNode left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this string left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this StringBuilder left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this char[] left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this byte[] left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this Stream left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this MemoryStream left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this TextReader left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this FileInfo left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this Uri left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this HttpResponseMessage left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this HttpContent left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this DirectoryInfo left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this JsonDocument left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    public static bool EqualAnyProcessingInstruction(this object left, XNode right)
        {
        return EqualAnyProcessingInstructionPrivate(left, right);
    }

    private static bool EqualAnyProcessingInstructionPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.HasCommon(XmlComparisonRuntime.ProcessingInstructionEntries(left), XmlComparisonRuntime.ProcessingInstructionEntries(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EqualAnyProcessingInstruction was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualAnyProcessingInstruction is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualAnyProcessingInstruction.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualAnyProcessingInstruction.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualAnyProcessingInstruction.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualAnyProcessingInstruction completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualAnyProcessingInstruction.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualAnyProcessingInstruction could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualAnyProcessingInstruction could not complete the requested XML operation.", exception);
        }
    }
}