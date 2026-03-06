// @ts-check

/**
 * Encrypts the given data using AES-GCM with the provided key.
 * @param {BufferSource} data The plaintext data to encrypt, provided as an ArrayBuffer or a TypedArray (e.g., Uint8Array).
 * @param {BufferSource} key The raw encryption key, provided as an ArrayBuffer or a TypedArray (e.g., Uint8Array). This should be a 256-bit key for AES-256-GCM.
 * @return {Promise<Uint8Array>} The IV concatenated with the ciphertext. The first 12 bytes are the IV, followed by the ciphertext.
 * @throws If encryption fails or if the input data or key is invalid.
 */
export async function encrypt(data, key) {
	const iv = crypto.getRandomValues(new Uint8Array(12)); // 96-bit IV for AES-GCM
	const alg = { name: "AES-GCM", iv: iv };
	const cryptoKey = await crypto.subtle.importKey("raw", key, alg, false, ["encrypt"]);
	const ciphertext = await crypto.subtle.encrypt(alg, cryptoKey, data);
	return new Uint8Array([...iv, ...new Uint8Array(ciphertext)]);
}

/**
 * Decrypts the given encrypted data using AES-GCM with the provided key.
 * @param {BufferSource} encryptedData The encrypted data to decrypt provided as an ArrayBuffer or a TypedArray (e.g., Uint8Array). The first 12 bytes should be the IV, followed by the ciphertext.
 * @param {BufferSource} key The raw decryption key, provided as an ArrayBuffer or a TypedArray (e.g., Uint8Array).
 * @returns {Promise<Uint8Array>} The decrypted plaintext data.
 * @throws If decryption fails, if the input data is invalid, or if the key is incorrect.
 */
export async function decrypt(encryptedData, key) {
	const dataView = encryptedData instanceof ArrayBuffer ? new Uint8Array(encryptedData) : encryptedData.buffer;
	const keyView = key instanceof ArrayBuffer ? new Uint8Array(key) : key.buffer;
	if (dataView.byteLength < 13) throw new Error("Invalid encrypted data.");

	const iv = dataView.slice(0, 12);
	const ciphertext = dataView.slice(12);
	const alg = { name: "AES-GCM", iv: iv };
	const cryptoKey = await crypto.subtle.importKey("raw", keyView, alg, false, ["decrypt"]);
	const plaintext = await crypto.subtle.decrypt(alg, cryptoKey, ciphertext);
	return new Uint8Array(plaintext);
}