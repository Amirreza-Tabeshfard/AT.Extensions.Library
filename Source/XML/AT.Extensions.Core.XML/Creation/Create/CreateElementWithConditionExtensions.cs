using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithConditionExtensions
    {
    public static XElement CreateElementWithCondition(this string elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this StringBuilder elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this char[] elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this byte[] elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this XDocument elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this XElement elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this XmlDocument elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this XmlNode elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this Stream elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this MemoryStream elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this TextReader elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this FileInfo elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this Uri elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    public static XElement CreateElementWithCondition(this object elementName, string value, Func<string, bool> condition)
        {
        return CreateElementWithConditionPrivate(elementName, value, condition);
    }

    private static XElement CreateElementWithConditionPrivate(object? __xmlSource, string value, Func<string, bool> condition)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(condition); if (!condition(value)) throw new ArgumentException("The value does not satisfy the supplied condition.", nameof(value)); return new XElement(elementName, value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithCondition could not complete the requested XML operation.", exception);
        }
    }
}