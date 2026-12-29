// v-reveal: cuộn tới đâu thì phần đó hiện dần lên. v-reveal="200" là trễ 200ms
export const reveal = {
  mounted(el, binding) {
    el.classList.add('reveal')
    el.style.transitionDelay = `${binding.value || 0}ms`

    const observer = new IntersectionObserver(([entry]) => {
      if (!entry.isIntersecting) return
      el.classList.add('show')
      observer.disconnect()
    }, { threshold: 0.15 })

    observer.observe(el)
    el.observer = observer
  },
  unmounted(el) {
    el.observer?.disconnect()
  },
}
