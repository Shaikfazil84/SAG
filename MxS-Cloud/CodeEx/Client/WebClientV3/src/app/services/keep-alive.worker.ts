/// <reference lib="webworker" />

// Keep-alive timer worker. Web Workers are not throttled by background-tab
// policies, so this ticks reliably even when the browser tab is hidden.
let intervalId: ReturnType<typeof setInterval> | null = null;

addEventListener('message', ({ data }) => {
  if (data === 'start') {
    if (intervalId) clearInterval(intervalId);
    intervalId = setInterval(() => postMessage('tick'), 30000);
  } else if (data === 'stop') {
    if (intervalId) {
      clearInterval(intervalId);
      intervalId = null;
    }
  }
});
