function arithmeticOperations() {
  function add(left, right) {
    if (left === null || left === undefined || right === null || right === undefined) {
      return { ok: false, error: "Inputs cannot be null or undefined." };
    }
    if (typeof left !== "number" || !Number.isFinite(left) || typeof right !== "number" || !Number.isFinite(right)) {
      return { ok: false, error: "Inputs must be finite numbers." };
    }
    if (left < 0 || right < 0) {
      return { ok: false, error: "Inputs cannot be negative." };
    }

    return { ok: true, value: left + right };
  }

  function subtract(left, right) {
    if (left === null || left === undefined || right === null || right === undefined) {
      return { ok: false, error: "Inputs cannot be null or undefined." };
    }
    if (typeof left !== "number" || !Number.isFinite(left) || typeof right !== "number" || !Number.isFinite(right)) {
      return { ok: false, error: "Inputs must be finite numbers." };
    }
    if (left < 0 || right < 0) {
      return { ok: false, error: "Inputs cannot be negative." };
    }

    return { ok: true, value: left - right };
  }

  function multiply(left, right) {
    if (left === null || left === undefined || right === null || right === undefined) {
      return { ok: false, error: "Inputs cannot be null or undefined." };
    }
    if (typeof left !== "number" || !Number.isFinite(left) || typeof right !== "number" || !Number.isFinite(right)) {
      return { ok: false, error: "Inputs must be finite numbers." };
    }
    if (left < 0 || right < 0) {
      return { ok: false, error: "Inputs cannot be negative." };
    }

    return { ok: true, value: left * right };
  }

  function divide(left, right) {
    if (left === null || left === undefined || right === null || right === undefined) {
      return { ok: false, error: "Inputs cannot be null or undefined." };
    }
    if (typeof left !== "number" || !Number.isFinite(left) || typeof right !== "number" || !Number.isFinite(right)) {
      return { ok: false, error: "Inputs must be finite numbers." };
    }
    if (left < 0 || right < 0) {
      return { ok: false, error: "Inputs cannot be negative." };
    }
    if (right === 0) {
      return { ok: false, error: "Division by zero is not allowed." };
    }

    return { ok: true, value: left / right };
  }

  return { add, subtract, multiply, divide };
}

module.exports = arithmeticOperations;
