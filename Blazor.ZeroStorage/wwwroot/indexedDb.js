// @ts-check

/**
 * In-memory cache for open IndexedDB database connections.
 * @type {Object<string, IDBDatabase>} 
 */
let dbCache = {};

/**
 * Opens an IndexedDB database with the specified name and version, creating object stores as needed based on the provided configuration.
 * @param {string} dbName The name of the IndexedDB database to open or create.
 * @param {number} version The version number of the database schema. Increment this to trigger onupgradeneeded and allow schema changes.
 * @param {Array<string>} stores An array of object store names to ensure exist in the database. If a store does not already exist, it will be created during the upgrade process.
 * @return {Promise<void>} A promise that resolves when the database is successfully opened or created.
 * @throws If there is an error opening the database.
 */
export async function open(dbName, version, stores) {
	close(dbName);

	return new Promise((resolve, reject) => {
		const request = indexedDB.open(dbName, version);

		request.onerror = (event) => {
			const target = /** @type {IDBOpenDBRequest} */ (event.target);
			console.error(`Database error: ${target.error?.message}`);
			reject(target.error);
		};

		request.onsuccess = (event) => {
			const target = /** @type {IDBOpenDBRequest} */ (event.target);
			dbCache[dbName] = target.result;
			resolve();
		};

		// Only fires if the DB is new, or if the version number increased
		request.onupgradeneeded = (event) => {
			const target = /** @type {IDBOpenDBRequest} */ (event.target);
			const db = target.result;

			// Loop through the stores and create any missing stores
			stores.forEach(store => {
				if (!db.objectStoreNames.contains(store)) {
					db.createObjectStore(store);
				}
			});
		};
	});
}

/**
 * Closes the connection to the specified IndexedDB database and removes it from the cache. After calling this function, the database will need to be reopened using openDb before performing any further operations.
 * @param {string} dbName The name of the IndexedDB database to close. This database must have been previously opened using openDb.
 * @throws If there is an error closing the database or if the specified database is not currently open.
 */
export function close(dbName) {
	const db = dbCache[dbName];
	if (db) {
		db.close();
		delete dbCache[dbName];
	}
}

/**
 * 
 * @param {string} dbName The name of the IndexedDB database to operate on. This database must have been previously opened using openDb.
 * @param {string} storeName The name of the object store within the database where the record should be added or updated. This store must have been defined during the database setup in openDb.
 * @param {string} key The primary key value for the record to be added or updated.
 * @param {any} record The record to be added or updated in the specified object store.
 * @returns {Promise<void>} A promise that resolves when the operation is complete.
 * @throws If there is an error performing the operation or if the specified database or object store is not currently open.
 */
export async function put(dbName, storeName, key, record) {
	const db = dbCache[dbName];
	if (!db) throw new Error(`Database '${dbName}' is not open.`);

	return new Promise((resolve, reject) => {
		const tx = db.transaction(storeName, "readwrite");
		const store = tx.objectStore(storeName);
		store.put(record, key);
		tx.oncomplete = () => resolve();
		tx.onerror = () => reject(tx.error);
	});
}

/**
 * Retrieves a record from the specified object store in the IndexedDB database by its primary key.
 * @param {string} dbName The name of the IndexedDB database to operate on. This database must have been previously opened using openDb.
 * @param {string} storeName The name of the object store within the database from which to retrieve the record. This store must have been defined during the database setup in openDb.
 * @param {string} key The primary key value of the record to retrieve.
 * @returns {Promise<any>} A promise that resolves with the retrieved record or null if not found.
 * @throws If there is an error retrieving the record or if the specified database or object store is not currently open.
 */
export async function get(dbName, storeName, key) {
	const db = dbCache[dbName];
	if (!db) throw new Error(`Database '${dbName}' is not open.`);

	return new Promise((resolve, reject) => {
		const tx = db.transaction(storeName, "readonly");
		const store = tx.objectStore(storeName);
		const request = store.get(key);
		request.onsuccess = () => resolve(request.result || null);
		request.onerror = () => reject(request.error);
	});
}

/**
 * Deletes a record from the specified object store in the IndexedDB database by its primary key.
 * @param {string} dbName The name of the IndexedDB database to operate on. This database must have been previously opened using openDb.
 * @param {string} storeName The name of the object store within the database from which to delete the record. This store must have been defined during the database setup in openDb.
 * @param {string} key The primary key value of the record to delete.
 * @returns {Promise<void>} A promise that resolves when the deletion is complete.
 * @throws If there is an error deleting the record or if the specified database or object store is not currently open.
 */
export async function remove(dbName, storeName, key) {
	const db = dbCache[dbName];
	if (!db) throw new Error(`Database '${dbName}' is not open.`);

	return new Promise((resolve, reject) => {
		const tx = db.transaction(storeName, "readwrite");
		const store = tx.objectStore(storeName);
		store.delete(key);
		tx.oncomplete = () => resolve();
		tx.onerror = () => reject(tx.error);
	});
}

/**
 * Clears all records from the specified object store in the IndexedDB database.
 * @param {string} dbName The name of the IndexedDB database to operate on. This database must have been previously opened using openDb.
 * @param {string} storeName The name of the object store within the database to clear. This store must have been defined during the database setup in openDb.
 * @returns {Promise<void>} A promise that resolves when the operation is complete.
 * @throws If there is an error performing the operation or if the specified database or object store is not currently open.
 */
export async function clear(dbName, storeName) {
	const db = dbCache[dbName];
	if (!db) throw new Error(`Database '${dbName}' is not open.`);

	return new Promise((resolve, reject) => {
		const tx = db.transaction(storeName, "readwrite");
		const store = tx.objectStore(storeName);
		store.clear();
		tx.oncomplete = () => resolve();
		tx.onerror = () => reject(tx.error);
	});
}