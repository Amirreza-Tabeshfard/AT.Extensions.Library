using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasProcessingInstructionNamesExtensions
    {
    public static bool HasProcessingInstructionNames(this XDocument source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this XElement source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this XNode source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this XContainer source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this XmlDocument source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this XmlElement source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this XmlNode source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this string source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this StringBuilder source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this char[] source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this byte[] source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this Stream source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this MemoryStream source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this TextReader source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this FileInfo source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this Uri source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this HttpResponseMessage source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this HttpContent source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this DirectoryInfo source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this JsonDocument source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    public static bool HasProcessingInstructionNames(this object source, IEnumerable<string> names)
        {
        return HasProcessingInstructionNamesPrivate(source, names);
    }

    private static bool HasProcessingInstructionNamesPrivate(object? __xmlSource, IEnumerable<string> names)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(names); var actual = source.DescendantNodes().OfType<XProcessingInstruction>().Select(__LocalFunction0).ToHashSet(StringComparer.OrdinalIgnoreCase); var expected = names.ToArray(); return expected.Length > 0 && expected.All(actual.Contains);

            String __LocalFunction0(XProcessingInstruction n)
                {
            return n.Target;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasProcessingInstructionNames was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasProcessingInstructionNames is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasProcessingInstructionNames.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasProcessingInstructionNames.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasProcessingInstructionNames.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasProcessingInstructionNames completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasProcessingInstructionNames.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasProcessingInstructionNames could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasProcessingInstructionNames could not complete the requested XML operation.", exception);
        }
    }
}