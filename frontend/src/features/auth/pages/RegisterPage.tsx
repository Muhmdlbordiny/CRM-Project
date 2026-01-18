import { Box, Paper, Typography, TextField, Button, Link } from '@mui/material'
import { Formik, Form, Field } from 'formik'
import * as Yup from 'yup'
import { useAppDispatch } from '../../../app/store'
import { setCredentials } from '../store/authSlice'
import { register } from '../api/authApi'
import { useNavigate, Link as RouterLink } from 'react-router-dom'

const RegisterSchema = Yup.object().shape({
  userName: Yup.string()
    .min(3, 'Username must be at least 3 characters')
    .required('Required'),
  email: Yup.string().email('Invalid email').required('Required'),
  password: Yup.string()
    .min(6, 'Password must be at least 6 characters')
    .required('Required'),
  confirmPassword: Yup.string()
    .oneOf([Yup.ref('password')], 'Passwords must match')
    .required('Required'),
  firstName: Yup.string(),
  lastName: Yup.string(),
  phoneNumber: Yup.string(),
})

export const RegisterPage = () => {
  const dispatch = useAppDispatch()
  const navigate = useNavigate()

  return (
    <Box
      display="flex"
      justifyContent="center"
      alignItems="center"
      minHeight="100vh"
      sx={{ backgroundColor: '#f5f5f5' }}
    >
      <Paper sx={{ p: 4, width: 500, maxWidth: '90%' }}>
        <Typography variant="h5" mb={2} textAlign="center">
          Create Account
        </Typography>
        <Formik
          initialValues={{
            userName: '',
            email: '',
            password: '',
            confirmPassword: '',
            firstName: '',
            lastName: '',
            phoneNumber: '',
          }}
          validationSchema={RegisterSchema}
          onSubmit={async (values, { setSubmitting, setErrors }) => {
            try {
              const response = await register({
                userName: values.userName,
                email: values.email,
                password: values.password,
                confirmPassword: values.confirmPassword,
                firstName: values.firstName || undefined,
                lastName: values.lastName || undefined,
                phoneNumber: values.phoneNumber || undefined,
              })
              if (response.success && response.data) {
                dispatch(setCredentials(response.data))
                navigate('/customers')
              } else {
                setErrors({ email: response.message || 'Registration failed' })
              }
            } catch (err: any) {
              setErrors({
                email: err.response?.data?.message || 'Registration failed',
              })
            } finally {
              setSubmitting(false)
            }
          }}
        >
          {({ errors, touched, handleChange, isSubmitting }) => (
            <Form>
              <Field
                as={TextField}
                fullWidth
                label="Username"
                name="userName"
                margin="normal"
                onChange={handleChange}
                error={!!errors.userName && !!touched.userName}
                helperText={touched.userName && errors.userName}
              />
              <Field
                as={TextField}
                fullWidth
                label="Email"
                name="email"
                type="email"
                margin="normal"
                onChange={handleChange}
                error={!!errors.email && !!touched.email}
                helperText={touched.email && errors.email}
              />
              <Box display="flex" gap={2}>
                <Field
                  as={TextField}
                  fullWidth
                  label="First Name"
                  name="firstName"
                  margin="normal"
                  onChange={handleChange}
                  error={!!errors.firstName && !!touched.firstName}
                  helperText={touched.firstName && errors.firstName}
                />
                <Field
                  as={TextField}
                  fullWidth
                  label="Last Name"
                  name="lastName"
                  margin="normal"
                  onChange={handleChange}
                  error={!!errors.lastName && !!touched.lastName}
                  helperText={touched.lastName && errors.lastName}
                />
              </Box>
              <Field
                as={TextField}
                fullWidth
                label="Phone Number"
                name="phoneNumber"
                margin="normal"
                onChange={handleChange}
                error={!!errors.phoneNumber && !!touched.phoneNumber}
                helperText={touched.phoneNumber && errors.phoneNumber}
              />
              <Field
                as={TextField}
                fullWidth
                label="Password"
                type="password"
                name="password"
                margin="normal"
                onChange={handleChange}
                error={!!errors.password && !!touched.password}
                helperText={touched.password && errors.password}
              />
              <Field
                as={TextField}
                fullWidth
                label="Confirm Password"
                type="password"
                name="confirmPassword"
                margin="normal"
                onChange={handleChange}
                error={!!errors.confirmPassword && !!touched.confirmPassword}
                helperText={touched.confirmPassword && errors.confirmPassword}
              />
              <Button
                type="submit"
                fullWidth
                variant="contained"
                sx={{ mt: 2 }}
                disabled={isSubmitting}
              >
                Register
              </Button>
              <Box mt={2} textAlign="center">
                <Typography variant="body2">
                  Already have an account?{' '}
                  <Link component={RouterLink} to="/login">
                    Login
                  </Link>
                </Typography>
              </Box>
            </Form>
          )}
        </Formik>
      </Paper>
    </Box>
  )
}
