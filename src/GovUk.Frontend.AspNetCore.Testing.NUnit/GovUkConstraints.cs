using System.Net;
using NUnit.Framework;
using NUnit.Framework.Constraints;

namespace GovUk.Frontend.AspNetCore.Testing.NUnit;

/// <summary>
/// GOV.UK Frontend constraints, added to NUnit's <see cref="Has"/> and <see cref="Is"/> as extension members, and to
/// <see cref="ConstraintExpression"/> so they combine with <c>Not</c>, <c>And</c> and <c>Or</c>.
/// </summary>
/// <remarks>
/// With C# 14 or later, use these as <c>Assert.That(doc, Has.ErrorSummaryContaining("…"))</c>. On older language
/// versions, create the constraints directly instead, e.g. <c>new ErrorSummaryContainingConstraint("…")</c>.
/// </remarks>
public static class GovUkConstraints
{
    extension(Has)
    {
        /// <summary>
        /// Checks that the error summary lists an error.
        /// </summary>
        /// <param name="expectedError">The error's text, e.g. <c>Enter your name</c>.</param>
        /// <returns>The constraint.</returns>
        public static ErrorSummaryContainingConstraint ErrorSummaryContaining(string expectedError) => new(expectedError);

        /// <summary>
        /// Checks that the error summary lists exactly these errors, in this order.
        /// </summary>
        /// <param name="expectedErrors">The errors' text, in the order they should be listed.</param>
        /// <returns>The constraint.</returns>
        /// <exception cref="ArgumentException"><paramref name="expectedErrors"/> is empty.</exception>
        public static ErrorSummaryWithErrorsConstraint ErrorSummaryWithErrors(params string[] expectedErrors) => new(expectedErrors);

        /// <summary>
        /// Checks that there's no error summary.
        /// </summary>
        public static NoErrorSummaryConstraint NoErrorSummary => new();

        /// <summary>
        /// Checks that the field with a name shows an error message.
        /// </summary>
        /// <remarks>
        /// To check a field by its label or legend, find it and use <c>Has.ErrorMessage(…)</c>:
        /// <c>Assert.That(doc.GetFieldByLabelOrLegend("Email address"), Has.ErrorMessage("Enter an email address"))</c>.
        /// </remarks>
        /// <param name="name">
        /// The field's name, e.g. <c>Email</c>: the name it's submitted with and its model state error is keyed by.
        /// </param>
        /// <param name="expectedError">The error message, e.g. <c>Enter an email address</c>.</param>
        /// <returns>The constraint.</returns>
        public static FieldErrorConstraint FieldError(string name, string expectedError) => new(name, expectedError);

        /// <summary>
        /// Checks that the field with a name doesn't show an error message.
        /// </summary>
        /// <param name="name">
        /// The field's name, e.g. <c>Email</c>: the name it's submitted with and its model state error is keyed by.
        /// </param>
        /// <returns>The constraint.</returns>
        public static NoFieldErrorConstraint NoFieldError(string name) => new(name);

        /// <summary>
        /// Checks that a <see cref="FormField"/> shows an error message.
        /// </summary>
        /// <param name="expectedError">The error message, e.g. <c>Enter an email address</c>.</param>
        /// <returns>The constraint.</returns>
        public static ErrorMessageConstraint ErrorMessage(string expectedError) => new(expectedError);

        /// <summary>
        /// Checks that a <see cref="FormField"/> doesn't show an error message.
        /// </summary>
        public static NoErrorMessageConstraint NoErrorMessage => new();

        /// <summary>
        /// Checks that there's a summary list row with a key. Follow it with
        /// <see cref="SummaryListRowConstraint.WithValue"/> to check the row's value.
        /// </summary>
        /// <param name="key">The row's key, e.g. <c>Email address</c>.</param>
        /// <returns>The constraint.</returns>
        public static SummaryListRowConstraint SummaryListRowWithKey(string key) => new(key);

        /// <summary>
        /// Checks that a summary list has exactly these rows, in this order.
        /// </summary>
        /// <param name="expectedRows">
        /// The rows' keys and values, in order; a <see langword="null"/> or empty value is a row with no value.
        /// </param>
        /// <returns>The constraint.</returns>
        public static SummaryListWithRowsConstraint SummaryListWithRows(params (string Key, string? Value)[] expectedRows) =>
            new(expectedRows);

        /// <summary>
        /// Checks that a notification banner contains some text: a whole line of its content, or all of it.
        /// </summary>
        /// <param name="expectedText">The text.</param>
        /// <returns>The constraint.</returns>
        public static NotificationBannerContainingConstraint NotificationBannerContaining(string expectedText) =>
            new(expectedText);

        /// <summary>
        /// Checks that a success notification banner contains some text: a whole line of its content, or all of it.
        /// </summary>
        /// <param name="expectedText">The text.</param>
        /// <returns>The constraint.</returns>
        public static NotificationBannerContainingConstraint SuccessNotificationBannerContaining(string expectedText) =>
            new(expectedText, requireSuccess: true);
    }

    extension(Is)
    {
        /// <summary>
        /// Checks that a response has a status code and is HTML.
        /// </summary>
        /// <param name="expectedStatusCode">The expected status code.</param>
        /// <returns>The constraint.</returns>
        public static HtmlResponseConstraint HtmlResponse(HttpStatusCode expectedStatusCode = HttpStatusCode.OK) =>
            new(expectedStatusCode);

        /// <summary>
        /// Checks that a response redirects to a location.
        /// </summary>
        /// <param name="expectedLocation">The URL the response should redirect to, relative or absolute.</param>
        /// <returns>The constraint.</returns>
        public static RedirectConstraint RedirectTo(string expectedLocation) => new(expectedLocation);
    }

    extension(ConstraintExpression expression)
    {
        /// <inheritdoc cref="ErrorSummaryContaining(string)"/>
        public ErrorSummaryContainingConstraint ErrorSummaryContaining(string expectedError) =>
            Append(expression, new ErrorSummaryContainingConstraint(expectedError));

        /// <inheritdoc cref="ErrorSummaryWithErrors(string[])"/>
        public ErrorSummaryWithErrorsConstraint ErrorSummaryWithErrors(params string[] expectedErrors) =>
            Append(expression, new ErrorSummaryWithErrorsConstraint(expectedErrors));

        /// <inheritdoc cref="FieldError(string, string)"/>
        public FieldErrorConstraint FieldError(string name, string expectedError) =>
            Append(expression, new FieldErrorConstraint(name, expectedError));

        /// <inheritdoc cref="ErrorMessage(string)"/>
        public ErrorMessageConstraint ErrorMessage(string expectedError) =>
            Append(expression, new ErrorMessageConstraint(expectedError));

        /// <inheritdoc cref="SummaryListRowWithKey(string)"/>
        public SummaryListRowConstraint SummaryListRowWithKey(string key) =>
            Append(expression, new SummaryListRowConstraint(key));

        /// <summary>
        /// Checks that a summary list has exactly these rows, in this order.
        /// </summary>
        /// <param name="expectedRows">
        /// The rows' keys and values, in order; a <see langword="null"/> or empty value is a row with no value.
        /// </param>
        /// <returns>The constraint.</returns>
        public SummaryListWithRowsConstraint SummaryListWithRows(params (string Key, string? Value)[] expectedRows) =>
            Append(expression, new SummaryListWithRowsConstraint(expectedRows));

        /// <inheritdoc cref="NotificationBannerContaining(string)"/>
        public NotificationBannerContainingConstraint NotificationBannerContaining(string expectedText) =>
            Append(expression, new NotificationBannerContainingConstraint(expectedText));

        /// <inheritdoc cref="SuccessNotificationBannerContaining(string)"/>
        public NotificationBannerContainingConstraint SuccessNotificationBannerContaining(string expectedText) =>
            Append(expression, new NotificationBannerContainingConstraint(expectedText, requireSuccess: true));

        /// <inheritdoc cref="HtmlResponse(HttpStatusCode)"/>
        public HtmlResponseConstraint HtmlResponse(HttpStatusCode expectedStatusCode = HttpStatusCode.OK) =>
            Append(expression, new HtmlResponseConstraint(expectedStatusCode));

        /// <inheritdoc cref="RedirectTo(string)"/>
        public RedirectConstraint RedirectTo(string expectedLocation) =>
            Append(expression, new RedirectConstraint(expectedLocation));
    }

    private static T Append<T>(ConstraintExpression expression, T constraint)
        where T : Constraint
    {
        ArgumentNullException.ThrowIfNull(expression);

        expression.Append(constraint);

        return constraint;
    }
}
