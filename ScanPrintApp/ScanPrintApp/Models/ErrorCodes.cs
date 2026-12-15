namespace ScanPrintApp.Models
{
    public static class ErrorCodes
    {

        public static class Mark
        {
            public static class Serialization
            {
                public const string INVALID_INPUT = "error.serialization.invalid_input";
                public const string ILLEGAL_CHARACTERS = "error.serialization.illegal_characters";
                public const string NULL_OR_EMPTY_INPUT = "error.null_or_empty";
            }
        }

        public static class Print
        {
            public const string QUEUE_IS_EMPTY = "error.print.empty_queue";
            public const string IS_BUSY = "error.print.busy";
            public const string CONNECTION_ISSUE = "error.print.connection_issue";
        }
    }
}
