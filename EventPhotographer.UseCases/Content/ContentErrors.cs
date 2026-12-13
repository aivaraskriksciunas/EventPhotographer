using EventPhotographer.UseCases.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventPhotographer.UseCases.Content;

public static class ContentErrors
{
    public static Error FileTypeNotAllowed => 
        new Error("Content.FileTypeNotAllowed", ErrorType.BusinessLogicError);
}
