using System;
using System.Collections.Generic;

namespace Pug.Collections.Generic.Extensions
{
	public static class DictionaryExtensions
	{
		// Restored for backward compatibility with 2.0.x callers. The internal Pug ReadOnlyDictionary class this
		// method used to return was removed, so it now wraps the dictionary in the BCL's ReadOnlyDictionary, which
		// behaves the same way: reads pass through, and every mutating member throws NotSupportedException.
		[Obsolete("Use System.Collections.ObjectModel.ReadOnlyDictionary instead")]
		public static IDictionary<TKey, TValue> ReadOnly<TKey, TValue>(this IDictionary<TKey, TValue> dictionary)
		{
			if (dictionary == null)
				return null;

			return new System.Collections.ObjectModel.ReadOnlyDictionary<TKey, TValue>(dictionary);
		}
	}
}
