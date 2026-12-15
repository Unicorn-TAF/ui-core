using System.Collections.Generic;
using Unicorn.Taf.Core.Verification.Matchers;
using Unicorn.UI.Core.Controls;
using Unicorn.UI.Core.Extensions;

namespace Unicorn.UI.Core.Matchers.IControlMatchers
{
    /// <summary>
    /// Matcher to check if UI controls list is empty.
    /// </summary>
    public class IsEmptyControlsListMatcher<T> : TypeSafeMatcher<IList<T>> where T : IControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IsEmptyControlsListMatcher{T}"/> class.
        /// </summary>
        public IsEmptyControlsListMatcher()
        {
        }

        /// <summary>
        /// Gets check description.
        /// </summary>
        public override string CheckDescription => "is empty";

        /// <summary>
        /// Checks if UI controls list is empty.
        /// </summary>
        /// <param name="actual">UI controls list under check</param>
        /// <returns>true - if controls list is empty; otherwise - false</returns>
        public override bool Matches(IList<T> actual)
        {
            if (actual == null)
            {
                DescribeMismatch("null");
                return Reverse;
            }

            var controlList = actual as ControlsList<T>;

            if (controlList != null)
            {
                bool isEmpty = controlList.IsEmpty();
                DescribeMismatch(isEmpty ? "is empty" : "is not empty");
                return isEmpty;
            }
            else
            {
                DescribeMismatch("not a controls list: " + actual.GetType());
                return Reverse;
            }
        }
    }
}
