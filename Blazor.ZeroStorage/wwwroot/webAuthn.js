/**
 * An AbortController instance used to cancel ongoing credential requests if needed.
 * @type {AbortController | null}
 */
let abortController = null;

/** Aborts any pending credential request initiated by the get() function. */
function abortPendingRequest() {
	abortController?.abort();
	abortController = null;
}

/**
 * Creates a new passkey credential using the WebAuthn API.
 * @param {string} name The name to associate with the passkey credential.
 * @returns {Promise<string | null>} The unique identifier of the created credential, or null if the operation was cancelled.
 * @throws If credential creation fails or if the WebAuthn API is not supported.
 */
export async function create(name) {
	abortPendingRequest();

	/** @type {CredentialCreationOptions} */
	const options = {
		publicKey: {
			challenge: crypto.getRandomValues(new Uint8Array(32)),
			rp: { name: "Blazor.ZeroStorage", id: window.location.hostname },
			user: {
				id: crypto.getRandomValues(new Uint8Array(16)), // Unique ID, prevents overwriting existing credentials
				name: name,
				displayName: name
			},
			pubKeyCredParams: [
				{ alg: -7, type: "public-key" },  // ES256
				{ alg: -257, type: "public-key" } // RS256
			],
			authenticatorSelection: {
				userVerification: "required",
				residentKey: "required",
				requireResidentKey: true
			},
			extensions: { prf: {} }
		}
	};

	try {
		const credential = await navigator.credentials.create(options);
		if (!(credential instanceof PublicKeyCredential)) throw new Error("Credential creation failed.");
		return credential.id;
	} catch (error) {
		if (error.name === "AbortError" || error.name === "NotAllowedError") return null;
		throw error;
	}
}

/**
 * Gets a derived key and unique identifier from a registered passkey credential using the WebAuthn API and PRF extension.
 * @param {Uint8Array<ArrayBuffer>} stableSalt A stable, non-secret salt value that is used as input to the PRF extension.
 * @param {'required' | 'conditional'} mediation The mediation requirement for the credential assertion ("required" or "conditional").
 * @returns {Promise<Uint8Array | null>} The derived 256-bit key or null if the operation was cancelled.
 * @throws If credential assertion fails, if the WebAuthn API or PRF extension is not supported.
 */
export async function get(stableSalt, mediation = "required") {
	abortPendingRequest();
	abortController = new AbortController();

	/** @type {CredentialRequestOptions } */
	const options = {
		publicKey: {
			challenge: crypto.getRandomValues(new Uint8Array(32)),
			rpId: window.location.hostname,
			userVerification: "required",
			extensions: { prf: { eval: { first: stableSalt } } }
		},
		mediation: mediation,
		signal: abortController.signal
	};

	try {
		const credential = await navigator.credentials.get(options);
		if (!(credential instanceof PublicKeyCredential)) throw new Error("Credential assertion failed.");

		const key = credential.getClientExtensionResults().prf?.results?.first;
		if (!(key instanceof ArrayBuffer)) throw new Error("WebAuthn PRF not supported on this device/browser.");

		return new Uint8Array(key);
	} catch (error) {
		if (error.name === "AbortError" || error.name === "NotAllowedError") return null;
		throw error;
	} finally {
		abortController = null;
	}
}