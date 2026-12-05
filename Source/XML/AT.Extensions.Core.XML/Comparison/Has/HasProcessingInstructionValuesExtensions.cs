using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasProcessingInstructionValuesExtensions
    {
    public static bool HasProcessingInstructionValues(this XDocument source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this XElement source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this XNode source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this XContainer source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this XmlDocument source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this XmlElement source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this XmlNode source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this string source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this StringBuilder source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this char[] source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this byte[] source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this Stream source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this MemoryStream source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this TextReader source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this FileInfo source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this Uri source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this HttpResponseMessage source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this HttpContent source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this DirectoryInfo source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this JsonDocument source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    public static bool HasProcessingInstructionValues(this object source, string value)
        {
        return HasProcessingInstructionValuesPrivate(source, value);
    }

    private static bool HasProcessingInstructionValuesPrivate(object? __xmlSource, string value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(value); return source.DescendantNodes().OfType<XProcessingInstruction>().Any(__LocalFunction0);

            Boolean __LocalFunction0(XProcessingInstruction n)
                {
            return n.Data == value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasProcessingInstructionValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasProcessingInstructionValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasProcessingInstructionValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasProcessingInstructionValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasProcessingInstructionValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasProcessingInstructionValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasProcessingInstructionValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasProcessingInstructionValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasProcessingInstructionValues could not complete the requested XML operation.", exception);
        }
    }
}