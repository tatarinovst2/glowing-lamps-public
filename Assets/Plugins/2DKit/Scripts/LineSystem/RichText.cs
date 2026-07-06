namespace Kit.Lines
{
    public static class RichText
    {
        public enum TextPurity
        {
            Full,
            Raw,
            RichTagsRemoved,
            GLTagsRemoved
        }
        
        public static string PureText(string thisText, TextPurity textPurity = TextPurity.Full)
        {
            bool isRichNow = false;

            string resultString = "";

            foreach (char character in thisText)
            {
                if (textPurity is TextPurity.Full or TextPurity.RichTagsRemoved)
                {
                    if (character is '<' or '>')
                    {
                        isRichNow = !isRichNow;
                        continue;
                    }
                }

                if (textPurity is TextPurity.Full or TextPurity.GLTagsRemoved)
                {
                    if (character is '{' or '}')
                    {
                        isRichNow = !isRichNow;
                        continue;
                    }
                }

                if (isRichNow == false)
                {
                    resultString += character;
                }
            }

            return resultString;
        }

        public static int ConvertRichTextIndexToPureTextIndex(string richText, int richTextIndex)
        {
            int tagsCharCount = 0;

            bool isTag = false;

            for (int i = richTextIndex - 1; i >= 0; i--)
            {
                if (richText[i] == '>')
                {
                    isTag = true;
                }
                else if (richText[i] == '<')
                {
                    isTag = false;
                }

                if (isTag)
                {
                    tagsCharCount += 1;
                }
            }

            return richTextIndex - tagsCharCount;
        }
        
        // Converts a pure text index to a rich text index
        // For example, if the rich text is "Hello, <color=red>world</color>!"
        // and the pure text index is 7 (w character), the rich text index would be 17
        public static int ConvertPureTextIndexToRichTextIndex(string richText, int pureTextIndex)
        {
            int tagsCharCount = 0;

            bool isTag = false;

            for (int i = 0; i < richText.Length; i++)
            {
                if (richText[i] == '<')
                {
                    isTag = true;
                }
                else if (richText[i] == '>')
                {
                    isTag = false;
                }

                if (isTag)
                {
                    tagsCharCount += 1;
                }

                if (pureTextIndex == i - tagsCharCount)
                {
                    return i;
                }
            }

            return pureTextIndex;
        }
    }
}