using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementFromListExtensions
    {
    public static XElement CreateElementFromList(this IEnumerable<object?> values, string elementName = "root")
        {
        return CreateElementFromListPrivate(values, elementName);
    }

    public static XElement CreateElementFromList(this List<object?> values, string elementName = "root")
        {
        return CreateElementFromListPrivate(values, elementName);
    }

    public static XElement CreateElementFromList(this IReadOnlyCollection<object?> values, string elementName = "root")
        {
        return CreateElementFromListPrivate(values, elementName);
    }

    public static XElement CreateElementFromList(this object[] values, string elementName = "root")
        {
        return CreateElementFromListPrivate(values, elementName);
    }

    public static XElement CreateElementFromList(this ArrayList values, string elementName = "root")
        {
        return CreateElementFromListPrivate(values, elementName);
    }

    public static XElement CreateElementFromList(this IEnumerable<string> values, string elementName = "root")
        {
        return CreateElementFromListPrivate(values, elementName);
    }

    public static XElement CreateElementFromList(this string[] values, string elementName = "root")
        {
        return CreateElementFromListPrivate(values, elementName);
    }

    public static XElement CreateElementFromList(this object values, string elementName = "root")
        {
        return CreateElementFromListPrivate(values, elementName);
    }

    private static XElement CreateElementFromListPrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var values = __xmlSource as IEnumerable<object?>;
            if (values is null)
                {
                if (__xmlSource is IEnumerable<string> __strings) values = __strings.Cast<object?>();
                else values = XmlExtensionRuntime.ToDocument(__xmlSource).Descendants().Cast<object?>();
            }
            ArgumentNullException.ThrowIfNull(values); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(values); return new XElement(elementName, values.Select(__LocalFunction0));

            XElement __LocalFunction0(Object? value)
                {
            return XmlExtensionRuntime.FromObject(value, "item");
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementFromList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementFromList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementFromList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementFromList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementFromList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementFromList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementFromList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementFromList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementFromList could not complete the requested XML operation.", exception);
        }
    }
}