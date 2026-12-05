using System.Collections.ObjectModel;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class WriteElementsToConsoleExtensions
    {
    public static int WriteElementsToConsole(this IEnumerable<XElement> source)
        {
        return WriteElementsToConsolePrivate(source);
    }

    public static int WriteElementsToConsole(this List<XElement> source)
        {
        return WriteElementsToConsolePrivate(source);
    }

    public static int WriteElementsToConsole(this XElement[] source)
        {
        return WriteElementsToConsolePrivate(source);
    }

    public static int WriteElementsToConsole(this ReadOnlyCollection<XElement> source)
        {
        return WriteElementsToConsolePrivate(source);
    }

    public static int WriteElementsToConsole(this XDocument source)
        {
        return WriteElementsToConsolePrivate(source);
    }

    public static int WriteElementsToConsole(this XElement source)
        {
        return WriteElementsToConsolePrivate(source);
    }

    public static int WriteElementsToConsole(this XContainer source)
        {
        return WriteElementsToConsolePrivate(source);
    }

    public static int WriteElementsToConsole(this XmlDocument source)
        {
        return WriteElementsToConsolePrivate(source);
    }

    public static int WriteElementsToConsole(this XmlNode source)
        {
        return WriteElementsToConsolePrivate(source);
    }

    public static int WriteElementsToConsole(this string source)
        {
        return WriteElementsToConsolePrivate(source);
    }

    public static int WriteElementsToConsole(this object source)
        {
        return WriteElementsToConsolePrivate(source);
    }

    private static int WriteElementsToConsolePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as IEnumerable<XElement>;
            if (source is null)
                {
                if (__xmlSource is XElement __element) source = new XElement[] { __element };
                else source = XmlExtensionRuntime.ToDocument(__xmlSource).Descendants();
            }
            ArgumentNullException.ThrowIfNull(source);
            var writtenCount = 0;
            foreach (var element in source)
                {
                Console.WriteLine(element);
                            writtenCount++;
            }
            return writtenCount;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for WriteElementsToConsole was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to WriteElementsToConsole is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for WriteElementsToConsole.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for WriteElementsToConsole.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during WriteElementsToConsole.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before WriteElementsToConsole completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by WriteElementsToConsole.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation WriteElementsToConsole could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("WriteElementsToConsole could not complete the requested XML operation.", exception);
        }
    }
}