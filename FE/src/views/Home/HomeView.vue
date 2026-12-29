<script setup>
import { computed, onMounted, ref } from 'vue'
import { skillNames } from '@/utils/charts'
import { useAuthStore } from '@/stores/auth'
import { getPrograms } from '@/services/programService'
import { getSpecialists } from '@/services/specialistService'
import { getError } from '@/services/api'
import { radarChart } from '@/utils/charts'
import { center } from '@/utils/center'
import { slides, reasons, steps, questions, gallery, sampleProgress, programImages } from '@/utils/homeContent'
import AppChart from '@/components/AppChart/AppChart.vue'
import CountUp from '@/components/CountUp/CountUp.vue'
import QuickCheck from '@/components/QuickCheck/QuickCheck.vue'
import SectionTitle from '@/components/SectionTitle/SectionTitle.vue'
import SpecialistCard from '@/components/SpecialistCard/SpecialistCard.vue'

const auth = useAuthStore()
const programs = ref([])
const specialists = ref([])
const error = ref('')

// chưa đăng nhập thì phải đăng nhập trước khi đặt lịch
const bookingLink = computed(() => (auth.isLoggedIn ? '/appointments' : '/login'))

const shortcuts = computed(() => [
  { icon: 'mdi-calendar-check', title: 'Đặt lịch đánh giá', text: 'Chọn ngày giờ phù hợp', to: bookingLink.value },
  { icon: 'mdi-book-open-variant', title: 'Chương trình', text: 'Theo độ tuổi của con', to: '/services' },
  { icon: 'mdi-account-group', title: 'Bác sĩ', text: 'Xem hồ sơ chuyên môn', to: '/specialists' },
  { icon: 'mdi-chart-box-outline', title: 'Tiến độ của con', text: 'Theo dõi từng buổi', to: auth.isLoggedIn ? '/children' : '/login' },
])

const sampleChart = radarChart(sampleProgress)

onMounted(async () => {
  try {
    programs.value = (await getPrograms()).data
    specialists.value = (await getSpecialists()).data
  } catch (e) {
    error.value = getError(e)
  }
})
</script>

<template>
  <!-- Banner: chữ đứng yên, chỉ ảnh trượt -->
  <div class="hero">
    <div class="slide-text">
      <p class="hero-eyebrow">Trung tâm LittleVoice</p>
      <h1>Mỗi đứa trẻ đều có <span class="mark">tiếng nói</span> của riêng mình</h1>
      <p class="lead">Đánh giá đúng, can thiệp phù hợp và đồng hành cùng gia đình từ buổi học đầu tiên.</p>
      <div class="d-flex flex-wrap ga-3">
        <v-btn color="secondary" size="large" :to="bookingLink">Đặt lịch đánh giá</v-btn>
        <v-btn variant="outlined" color="primary" size="large" to="/services">Xem chương trình</v-btn>
      </div>
    </div>
    <div class="hero-photos">
      <v-carousel cycle interval="5000" height="100%" hide-delimiter-background show-arrows="hover" class="h-100">
        <v-carousel-item v-for="slide in slides" :key="slide.image">
          <img :src="slide.image" :alt="slide.alt" />
        </v-carousel-item>
      </v-carousel>
      <div class="progress-card">
        <p>Tiến độ sau mỗi buổi <small>(ví dụ)</small></p>
        <div v-for="(name, i) in skillNames" :key="name" class="bar-row">
          <span>{{ name }}</span>
          <div class="bar"><i :style="{ width: sampleProgress[1].data[i] * 10 + '%', animationDelay: i * 150 + 'ms' }"></i></div>
          <b>{{ sampleProgress[1].data[i] }}</b>
        </div>
      </div>
    </div>
  </div>

  <!-- 4 lối tắt -->
  <v-container class="py-0">
    <div class="shortcuts">
      <RouterLink v-for="item in shortcuts" :key="item.title" :to="item.to" class="shortcut">
        <span class="icon-box"><v-icon :icon="item.icon" /></span>
        <span>
          <strong>{{ item.title }}</strong>
          <small>{{ item.text }}</small>
        </span>
      </RouterLink>
    </div>
  </v-container>

  <!-- Số chạy -->
  <v-container class="pt-12 pb-0">
    <div class="stats-row" v-reveal>
      <div><strong><CountUp :value="programs.length" /></strong><span>chương trình khám và can thiệp</span></div>
      <div><strong><CountUp :value="specialists.length" /></strong><span>bác sĩ đồng hành</span></div>
      <div><strong><CountUp :value="4" /></strong><span>kỹ năng theo dõi mỗi buổi</span></div>
      <div><strong><CountUp :value="steps.length" /></strong><span>bước từ đánh giá đến theo dõi</span></div>
    </div>
  </v-container>

  <!-- Giới thiệu -->
  <section class="section">
    <v-container>
      <v-row align="center">
        <v-col v-reveal cols="12" md="6">
          <div class="collage">
            <img src="/images/dang-ky.jpg" alt="Phụ huynh trao đổi về con" />
            <img src="/images/dang-nhap.jpg" alt="Các bé ngồi chơi" />
          </div>
        </v-col>
        <v-col v-reveal="150" cols="12" md="6" class="pl-md-12">
          <p class="eyebrow">Về trung tâm</p>
          <h2 class="section-title">Đồng hành cùng gia đình, không chỉ dạy con nói</h2>
          <p class="mb-4">
            Mỗi trẻ có một tốc độ phát triển ngôn ngữ riêng. Trung tâm bắt đầu bằng việc đánh giá
            đúng khả năng hiện tại của con, sau đó xây dựng kế hoạch học phù hợp.
          </p>
          <div class="check-row"><v-icon icon="mdi-check-circle" color="primary" />Kế hoạch riêng cho từng trẻ</div>
          <div class="check-row"><v-icon icon="mdi-check-circle" color="primary" />Nhận xét sau mỗi buổi học</div>
          <div class="check-row"><v-icon icon="mdi-check-circle" color="primary" />Hướng dẫn phụ huynh luyện ở nhà</div>
          <v-btn color="primary" size="large" class="mt-5" :to="bookingLink">Đăng ký tư vấn</v-btn>
        </v-col>
      </v-row>
    </v-container>
  </section>

  <!-- Chương trình (lấy từ API) -->
  <section class="section section-gray">
    <v-container>
      <SectionTitle v-reveal eyebrow="Dịch vụ" title="Chương trình can thiệp" text="Chọn theo độ tuổi và nhu cầu của con." />
      <v-alert v-if="error" type="error" variant="tonal" class="mb-6">{{ error }}</v-alert>
      <v-row>
        <v-col v-for="(program, index) in programs" :key="program.id" v-reveal="index * 100" cols="12" sm="6" md="3">
          <RouterLink :to="`/programs/${program.id}`" class="doctor-card">
            <img :src="programImages[index % programImages.length]" :alt="program.name" class="card-img" />
            <div class="doctor-body">
              <p class="eyebrow">{{ program.ageRange }}</p>
              <h3>{{ program.name }}</h3>
              <p class="muted text-body-2 mb-4 clamp">{{ program.description }}</p>
              <span class="more mt-auto">Xem chi tiết <v-icon icon="mdi-arrow-right" size="16" /></span>
            </div>
          </RouterLink>
        </v-col>
      </v-row>
    </v-container>
  </section>

  <!-- Vì sao chọn -->
  <section class="section section-dark">
    <v-container>
      <SectionTitle v-reveal eyebrow="Vì sao chọn LittleVoice" title="Cách chúng tôi làm việc" />
      <v-row>
        <v-col v-for="(item, index) in reasons" :key="item.title" v-reveal="index * 100" cols="12" sm="6" md="3">
          <div class="reason">
            <v-icon :icon="item.icon" size="40" />
            <h3>{{ item.title }}</h3>
            <p>{{ item.text }}</p>
          </div>
        </v-col>
      </v-row>
    </v-container>
  </section>

  <!-- Theo dõi tiến độ -->
  <section class="section">
    <v-container>
      <v-row align="center">
        <v-col v-reveal cols="12" md="6" class="pr-md-12">
          <p class="eyebrow">Theo dõi tiến độ</p>
          <h2 class="section-title">Nhìn thấy sự tiến bộ của con bằng biểu đồ</h2>
          <p class="mb-5">
            Sau mỗi buổi, bác sĩ chấm 4 kỹ năng và ghi nhận xét. Phụ huynh xem lại toàn bộ quá trình
            trong hồ sơ của con và in báo cáo khi cần.
          </p>
          <v-btn color="primary" size="large" :to="auth.isLoggedIn ? '/children' : '/register'">Xem hồ sơ của con</v-btn>
        </v-col>
        <v-col cols="12" md="6">
          <div v-reveal="150" class="side-card chart-card">
            <p class="font-weight-bold">Ví dụ minh họa</p>
            <AppChart :options="sampleChart" :height="320" />
          </div>
        </v-col>
      </v-row>
    </v-container>
  </section>

  <!-- Kiểm tra nhanh -->
  <section class="section section-gray">
    <v-container style="max-width: 1040px">
      <SectionTitle
        v-reveal
        eyebrow="Kiểm tra nhanh"
        title="Con bạn có cần được đánh giá?"
        text="Chọn độ tuổi của con và đánh dấu biểu hiện bạn nhìn thấy. Trẻ mất đi kỹ năng đã có thì nên đi khám sớm."
      />
      <QuickCheck v-reveal :booking-link="bookingLink" />
    </v-container>
  </section>

  <!-- Quy trình -->
  <section class="section">
    <v-container>
      <SectionTitle v-reveal eyebrow="Quy trình" title="4 bước đồng hành cùng con" />
      <v-row>
        <v-col v-for="(step, index) in steps" :key="step.title" v-reveal="index * 150" cols="12" sm="6" md="3">
          <div class="process">
            <span>{{ index + 1 }}</span>
            <h3>{{ step.title }}</h3>
            <p class="muted">{{ step.text }}</p>
          </div>
        </v-col>
      </v-row>
    </v-container>
  </section>

  <!-- Đội ngũ bác sĩ -->
  <section class="section section-gray">
    <v-container>
      <SectionTitle v-reveal eyebrow="Đội ngũ" title="Bác sĩ của trung tâm" />
      <v-row justify="center">
        <v-col v-for="item in specialists.slice(0, 3)" :key="item.id" cols="12" sm="6" md="4">
          <SpecialistCard :specialist="item" />
        </v-col>
      </v-row>
    </v-container>
  </section>

  <!-- Hỏi đáp -->
  <section class="section">
    <v-container style="max-width: 860px">
      <SectionTitle v-reveal eyebrow="Hỏi đáp" title="Phụ huynh thường hỏi" />
      <v-expansion-panels variant="accordion">
        <v-expansion-panel v-for="item in questions" :key="item.q" :title="item.q" :text="item.a" />
      </v-expansion-panels>
    </v-container>
  </section>

  <!-- Ảnh minh họa -->
  <div class="photo-strip">
    <figure v-for="item in gallery" :key="item.image">
      <img :src="item.image" :alt="item.title" />
      <figcaption>{{ item.title }}</figcaption>
    </figure>
  </div>

  <!-- Kêu gọi đặt lịch -->
  <section class="cta">
    <v-container class="d-flex align-center justify-space-between flex-wrap ga-6">
      <div>
        <h2>Bạn đang lo lắng về việc nói của con?</h2>
        <p>Đặt một buổi đánh giá để biết con đang ở đâu và cần hỗ trợ gì.</p>
      </div>
      <div class="d-flex flex-wrap ga-3">
        <v-btn color="primary" size="large" :to="bookingLink">Đặt lịch ngay</v-btn>
        <v-btn variant="outlined" color="primary" size="large" prepend-icon="mdi-phone" :href="`tel:${center.hotline.replace(/\s/g, '')}`">
          {{ center.hotline }}
        </v-btn>
      </div>
    </v-container>
  </section>
</template>

<style src="./HomeView.css"></style>
