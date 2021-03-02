using EllipticCurve;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.DomainServices
{
    /// <summary>
    /// This class allows you to use the Event Webhook feature. Read the docs for
    /// more details: https://sendgrid.com/docs/for-developers/tracking-events/event
    /// </summary>
    public class SendgridRequestValidator
    {
        /// <summary>
        /// Signature verification HTTP header name for the signature being sent.
        /// </summary>
        public const string SIGNATURE_HEADER = "X-Twilio-Email-Event-Webhook-Signature";

        /// <summary>
        /// Timestamp HTTP header name for timestamp.
        /// </summary>
        public const string TIMESTAMP_HEADER = "X-Twilio-Email-Event-Webhook-Timestamp";

        /// <summary>
        /// Convert the public key string to a <see cref="PublicKey"/>.
        /// </summary>
        /// <param name="publicKey">verification key under Mail Settings</param>
        /// <returns>public key using the ECDSA algorithm</returns>
        public PublicKey ConvertPublicKeyToECDSA(string publicKey)
        {
            return PublicKey.fromPem(publicKey);
        }

        /// <summary>
        /// Verify signed event webhook requests.
        /// </summary>
        /// <param name="publicKey">elliptic curve public key</param>
        /// <param name="payload">event payload in the request body</param>
        /// <param name="signature">value obtained from the 'X-Twilio-Email-Event-Webhook-Signature' header</param>
        /// <param name="timestamp">value obtained from the 'X-Twilio-Email-Event-Webhook-Timestamp' header</param>
        /// <returns>true or false if signature is valid</returns>
        public bool VerifySignature(PublicKey publicKey, string payload, string signature, string timestamp)
        {
            var timestampedPayload = timestamp + payload;
            var decodedSignature = Signature.fromBase64(signature);

            return Ecdsa.verify(timestampedPayload, decodedSignature, publicKey);
        }


        //public bool CustomVerifySignature(string publicKey, string payload, string signature, string timestamp)
        //{
        //    var asn = new System.Formats.(Oid.)
        //    var param = new ECParameters { D = null, Curve = ECCurve.NamedCurves.};
        //    var timestampedPayload = timestamp + payload;
        //    var decodedSignature = Signature.fromBase64(signature);

        //    return Ecdsa.verify(timestampedPayload, decodedSignature, publicKey);
        //}
    }
}
