const getMeasurement = async (endpoint, elementId) => {
    const res = await fetch(`http://172.0.0.1/api/${endpoint}`)

    if (res.status === 200) {
        const data = await res.json()

        const element = document.querySelector(`#${elementId}`)
        element.innerHTML = `<span class="fs-5xl">${data.value}</span> <span class="fs-2xl ms-3">${data.unit}</span>`
    }
}

const getData = async () => {
    await getMeasurement("temperature/outside/latest", "outside-temperature")
    await getMeasurement("temperature/inside/latest", "inside-temperature")
    await getMeasurement("humidity/inside/latest", "inside-humidity")
    await getMeasurement("pressure/inside/latest", "inside-pressure")
}

setInterval(() => {
    getData()
}, 60_000)

getData()