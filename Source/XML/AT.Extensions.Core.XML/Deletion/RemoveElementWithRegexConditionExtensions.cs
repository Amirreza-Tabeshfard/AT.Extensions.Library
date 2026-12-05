using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveElementWithRegexConditionExtensions
    {
    public static XDocument RemoveElementWithRegexCondition(this XDocument source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this XElement source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this XNode source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this XContainer source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this XmlDocument source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this XmlElement source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this XmlNode source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this string source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this StringBuilder source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this char[] source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this byte[] source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this Stream source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this MemoryStream source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this TextReader source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this FileInfo source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this Uri source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this HttpResponseMessage source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this HttpContent source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this DirectoryInfo source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this JsonDocument source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    public static XDocument RemoveElementWithRegexCondition(this object source, string pattern, Func<XElement, bool> predicate)
        {
        return RemoveElementWithRegexConditionPrivate(source, pattern, predicate);
    }

    private static XDocument RemoveElementWithRegexConditionPrivate(object? __xmlSource, string pattern, Func<XElement, bool> predicate)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var element in source.Descendants().Where(__LocalFunction0).ToList()) element.Remove();
            return source;

            Boolean __LocalFunction0(XElement e)
                {
            return predicate(e) && Regex.IsMatch(e.Value, pattern, RegexOptions.CultureInvariant);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveElementWithRegexCondition was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveElementWithRegexCondition is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveElementWithRegexCondition.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveElementWithRegexCondition.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveElementWithRegexCondition.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveElementWithRegexCondition completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveElementWithRegexCondition.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveElementWithRegexCondition could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveElementWithRegexCondition could not complete the requested XML operation.", exception);
        }
    }
}