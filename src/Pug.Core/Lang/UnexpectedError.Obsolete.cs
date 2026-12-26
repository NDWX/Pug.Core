using System;

namespace Pug.Lang
{
	// Restored for backward compatibility with 2.0.x callers. In 2.1.0 this record was replaced by the
	// Pug.UnexpectedError exception class, which the Failure and PossibleErrors records now use, so this
	// record exists only so that code built against 2.0.x still compiles and loads.
	[Obsolete( "Use Pug.UnexpectedError instead" )]
	public record UnexpectedError : ErrorBase
	{
		public UnexpectedError( string message ) : base( message )
		{

		}
	}
}
