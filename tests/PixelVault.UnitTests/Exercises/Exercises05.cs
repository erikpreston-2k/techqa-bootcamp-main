using Moq;
using NUnit.Framework;
using PixelVault.Payment.Domain;
using PixelVault.Payment.Services;
using PixelVault.UnitTests.Answers.TestObjects;

namespace PixelVault.UnitTests.Exercises;

/*
 * These exercises use the SimplePaymentService class in the TestObjects folder as you refactored it
 * in Exercises04: it receives its fraud scorer and payment processor through its constructor.
 * Instead of passing in the real FraudScorer and SimulatedPaymentProcessor, you will now pass in mocks.
 */
[TestFixture]
public class Exercises05
{
    [Test]
    public async Task ChargeAsync_PaymentBlockedByFraudCheck_IsDeclinedAndCardIsNotCharged()
    {
        /*
         * TODO: create a mock IFraudScorer that returns a FraudAssessment with a score of 85
         * and IsBlocked set to true, whatever input it is given. The list of reasons should contain
         * a single reason for the fraud suspicion, for example, "High-risk transaction".
         * Note that the amount and the email address used below would give a score of 0
         * with the real FraudScorer: the mock decides the outcome of the fraud check.
         */

        var FraudAssessor = new Mock<IFraudScorer>();
        FraudAssessor
            .Setup(assessor => assessor.Assess(It.IsAny<FraudCheckInput>()))
            .Returns(new FraudAssessment(85, true, ["High-risk transaction"]));

        /*
         * TODO: create a mock IPaymentProcessor. It does not need a Setup(): the card should never be charged.
         */

        var PaymentProcess = new Mock<IPaymentProcessor>();

        /*
         * TODO: create a SimplePaymentService, passing in the mocked objects, and call ChargeAsync
         * with an amount of 100.00m, email address "player@example.com", card number "4242424242424242"
         * and an empty list of previous attempts.
         */

        var SimplePaymentService = new SimplePaymentService(FraudAssessor.Object, PaymentProcess.Object);

        var result = await SimplePaymentService.ChargeAsync(100.00m, "player@example.com", "4242424242424242", []);
        /*
         * TODO: verify that the payment was declined with decline code FRAUD_SUSPECTED,
         * and that the ChargeAsync method of the payment processor was never called.
         */
         using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Status, Is.EqualTo(PaymentStatus.Declined));
            Assert.That(result.DeclineCode, Is.EqualTo("FRAUD_SUSPECTED"));
        }

        PaymentProcess.Verify(process => process.ChargeAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task ChargeAsync_PaymentProcessorReturnsError_PaymentFailsWithProcessorError()
    {
        /*
         * TODO: create a mock IFraudScorer that returns a FraudAssessment with a score of 0
         * and IsBlocked set to false, whatever input it is given. The list of reasons should be empty.
         */

        var FraudAssessor = new Mock<IFraudScorer>();
        FraudAssessor
            .Setup(scorer => scorer.Assess(It.IsAny<FraudCheckInput>()))
            .Returns(new FraudAssessment(0, false, []));

        /*
         * TODO: create a mock IPaymentProcessor whose ChargeAsync method returns a ProcessorResult
         * with outcome ProcessorOutcome.Error. ChargeAsync is asynchronous: use ReturnsAsync() instead of Returns().
         */
        var PaymentProcess = new Mock<IPaymentProcessor>();
        PaymentProcess
            .Setup(p => p.ChargeAsync(It.IsAny<string>(), It.IsAny<decimal>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ProcessorResult(ProcessorOutcome.Error, Message: "Processing Error"));


        /*
         * TODO: create a SimplePaymentService, passing in the mocked objects, and call ChargeAsync
         * with an amount of 100.00m, email address "player@example.com", card number "4242424242424242"
         * and an empty list of previous attempts.
         */
        var SimplePaymentService = new SimplePaymentService(FraudAssessor.Object, PaymentProcess.Object);
        var result = await SimplePaymentService.ChargeAsync(100.00m, "player@example.com", "4242424242424242", []);

        /*
         * TODO: verify that the payment failed with decline code PROCESSOR_ERROR,
         * and that the ChargeAsync method of the payment processor was called exactly once,
         * with the card number and the amount passed to the SimplePaymentService.
         */
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Status, Is.EqualTo(PaymentStatus.Failed));
            Assert.That(result.DeclineCode, Is.EqualTo("PROCESSOR_ERROR"));
        }

        PaymentProcess.Verify(
            process => process.ChargeAsync("4242424242424242", 100.00m, It.IsAny<CancellationToken>()), Times.Once
        );
    }
}
